using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ProyectoIndividual.Datos
{
    #region DTOs de Respuesta DeepFace

    public class DeepFaceRecognitionResult
    {
        [JsonProperty("match")]
        public bool Match { get; set; }

        [JsonProperty("identity")]
        public string Identity { get; set; }

        [JsonProperty("distance")]
        public double? Distance { get; set; }

        [JsonProperty("threshold")]
        public double? Threshold { get; set; }

        [JsonProperty("confidence")]
        public double Confidence { get; set; }

        [JsonProperty("detection_status")]
        public string DetectionStatus { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("execution_time_ms")]
        public double ExecutionTimeMs { get; set; }

        [JsonIgnore]
        public bool IsServiceAvailable { get; set; } = true;
    }

    public class DeepFaceSyncResult
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("enrolled_count")]
        public int EnrolledCount { get; set; }
    }

    public class DeepFaceHealthResult
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("engine")]
        public string Engine { get; set; }

        [JsonProperty("model")]
        public string Model { get; set; }

        [JsonProperty("detector")]
        public string Detector { get; set; }

        [JsonProperty("database_ready")]
        public bool DatabaseReady { get; set; }

        [JsonProperty("total_subjects")]
        public int TotalSubjects { get; set; }

        [JsonProperty("model_ready")]
        public bool ModelReady { get; set; }

        [JsonProperty("model_error")]
        public string ModelError { get; set; }
    }

    #endregion

    /// <summary>
    /// Cliente HTTP tipado y resiliente para el Microservicio de Deep Learning (DeepFace / FastAPI).
    /// Emplea HttpClient singleton estático para evitar agotamiento de sockets bajo alta concurrencia.
    /// </summary>
    public class DeepFaceClient
    {
        private static readonly HttpClient _httpClient;
        private static readonly string _baseUrl;

        static DeepFaceClient()
        {
            _baseUrl = ConfigurationManager.AppSettings["DeepFaceServiceUrl"];
            if (string.IsNullOrWhiteSpace(_baseUrl))
            {
                _baseUrl = "http://127.0.0.1:8000";
            }

            if (!_baseUrl.EndsWith("/"))
            {
                _baseUrl += "/";
            }

            Uri baseAddress;
            if (!Uri.TryCreate(_baseUrl, UriKind.Absolute, out baseAddress) ||
                (baseAddress.Scheme != Uri.UriSchemeHttp && baseAddress.Scheme != Uri.UriSchemeHttps))
            {
                throw new ConfigurationErrorsException(
                    "DeepFaceServiceUrl debe ser una URL HTTP o HTTPS absoluta.");
            }

            _httpClient = new HttpClient
            {
                BaseAddress = baseAddress,
                Timeout = TimeSpan.FromSeconds(150)
            };
        }

        public async Task<DeepFaceRecognitionResult> ReconocerRostroAsync(byte[] imagenBytes, CancellationToken cancellationToken = default)
        {
            if (imagenBytes == null || imagenBytes.Length == 0)
            {
                return new DeepFaceRecognitionResult
                {
                    Match = false,
                    DetectionStatus = "EMPTY_FRAME",
                    Message = "El fotograma enviado está vacío.",
                    IsServiceAvailable = true
                };
            }

            try
            {
                using (var content = new MultipartFormDataContent())
                using (var imageContent = new ByteArrayContent(imagenBytes))
                {
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    content.Add(imageContent, "file", "sensor_capture.jpg");

                    using (var response = await _httpClient.PostAsync("api/v1/recognize", content, cancellationToken).ConfigureAwait(false))
                    {
                        string jsonString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                        if (response.IsSuccessStatusCode)
                        {
                            var res = JsonConvert.DeserializeObject<DeepFaceRecognitionResult>(jsonString);
                            if (res == null)
                            {
                                return new DeepFaceRecognitionResult
                                {
                                    Match = false,
                                    DetectionStatus = "INVALID_RESPONSE",
                                    Message = "El microservicio biométrico devolvió una respuesta vacía.",
                                    IsServiceAvailable = false
                                };
                            }

                            res.IsServiceAvailable = true;
                            return res;
                        }

                        return new DeepFaceRecognitionResult
                        {
                            Match = false,
                            DetectionStatus = "HTTP_ERROR",
                            Message = $"Error del microservicio biométrico (HTTP {(int)response.StatusCode}): {jsonString}",
                            IsServiceAvailable = true
                        };
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return new DeepFaceRecognitionResult
                {
                    Match = false,
                    DetectionStatus = "TIMEOUT",
                    Message = "Timeout de conexión al microservicio de Deep Learning.",
                    IsServiceAvailable = false
                };
            }
            catch (HttpRequestException ex)
            {
                return new DeepFaceRecognitionResult
                {
                    Match = false,
                    DetectionStatus = "SERVICE_UNAVAILABLE",
                    Message = "Microservicio DeepFace no disponible: " + ex.Message,
                    IsServiceAvailable = false
                };
            }
            catch (Exception ex)
            {
                return new DeepFaceRecognitionResult
                {
                    Match = false,
                    DetectionStatus = "EXCEPTION",
                    Message = "Excepción en comunicación biométrica: " + ex.Message,
                    IsServiceAvailable = false
                };
            }
        }

        public DeepFaceRecognitionResult ReconocerRostro(byte[] imagenBytes)
        {
            try
            {
                return Task.Run(() => ReconocerRostroAsync(imagenBytes)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                return new DeepFaceRecognitionResult
                {
                    Match = false,
                    DetectionStatus = "SYNC_WRAPPER_ERROR",
                    Message = ex.Message,
                    IsServiceAvailable = false
                };
            }
        }

        public bool SincronizarBaseBiometrica()
        {
            try
            {
                using (var response = _httpClient.PostAsync("api/v1/sync", null).GetAwaiter().GetResult())
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        System.Diagnostics.Trace.TraceError(
                            "DeepFace database sync failed with HTTP {0}.",
                            (int)response.StatusCode);
                    }

                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("DeepFace database sync failed: {0}", ex);
                return false;
            }
        }

        public DeepFaceHealthResult ObtenerEstadoSalud()
        {
            try
            {
                using (var response = _httpClient.GetAsync("api/v1/health").GetAwaiter().GetResult())
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        return JsonConvert.DeserializeObject<DeepFaceHealthResult>(json);
                    }

                    System.Diagnostics.Trace.TraceWarning(
                        "DeepFace health check returned HTTP {0}.",
                        (int)response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("DeepFace health check failed: {0}", ex.Message);
            }

            return new DeepFaceHealthResult
            {
                Status = "OFFLINE",
                Engine = "No conectado",
                Model = "N/D",
                DatabaseReady = false
            };
        }

        public bool EstaServicioActivo()
        {
            var salud = ObtenerEstadoSalud();
            return salud != null && salud.Status == "ONLINE" && salud.ModelReady;
        }
    }
}
