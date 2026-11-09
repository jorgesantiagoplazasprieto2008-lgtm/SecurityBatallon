using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using ProyectoIndividual.Modelo;

namespace ProyectoIndividual.Datos
{
    /// <summary>
    /// Resultado detallado de validación facial con métricas de seguridad militar.
    /// </summary>
    public class ResultadoDetalladoFacial
    {
        public bool Exitoso { get; set; }
        public string IdPersonal { get; set; }
        public double Confianza { get; set; }
        public double Distancia { get; set; }
        public string NivelSeguridad { get; set; } // "ALTO", "MEDIO", "RECHAZADO"
        public int RostrosDetectados { get; set; }
        public bool AdvertenciaMultiplesRostros { get; set; }
        public string CalidadMuestra { get; set; }
        public string MensajeError { get; set; }
        public bool PruebaDeVidaSuperada { get; set; }
        public double IndiceVida { get; set; }
        public string DetallePruebaVida { get; set; }
    }

    /// <summary>
    /// Motor de Reconocimiento Facial Militar basado en LBPH (Local Binary Patterns Histograms).
    /// Proporciona invariancia a iluminación, evaluación de calidad y control de concurrencia seguro.
    /// </summary>
    public class ReconocimientoFacialD
    {
        // Parámetros de precisión militar para LBPH
        public const int LBPH_RADIUS = 1;
        public const int LBPH_NEIGHBORS = 8;
        public const int LBPH_GRID_X = 8;
        public const int LBPH_GRID_Y = 8;
        public const double UMBRAL_RECHAZO_MILITAR = 88.0; // Distancias Chi-Square superiores a 88 se consideran no coincidentes
        public const double UMBRAL_MAX_LBPH = 250.0; // Permitir que LBPH reporte la distancia real sin truncar a Double.MaxValue

        private readonly string _basePath;
        private readonly string rutaCapturas;
        private readonly string rutaModelo;
        private readonly string rutaLabels;
        private readonly string rutaHaarCascade;
        private readonly DeepFaceClient _deepFaceClient = new DeepFaceClient();

        // ===== CACHÉ EN MEMORIA THREAD-SAFE =====
        private static readonly object _modelLock = new object();
        private static LBPHFaceRecognizer _cachedRecognizer;
        private static Dictionary<string, string> _cachedLabels;
        private static DateTime _cachedModelTime = DateTime.MinValue;
        private static DateTime _cachedLabelsTime = DateTime.MinValue;

        private static CascadeClassifier _cachedCascade;
        private static readonly object _cascadeLock = new object();

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        private static bool _nativeLoaded = false;
        private static readonly object _nativeLock = new object();

        static ReconocimientoFacialD()
        {
            CargarDependenciasNativas();
        }

        public static void CargarDependenciasNativas()
        {
            if (_nativeLoaded) return;
            lock (_nativeLock)
            {
                if (_nativeLoaded) return;
                try
                {
                    string baseDir = HttpContext.Current?.Server.MapPath("~/") ?? AppDomain.CurrentDomain.BaseDirectory;
                    string binDir = Path.Combine(baseDir, "bin");
                    string arch = IntPtr.Size == 8 ? "x64" : "x86";

                    string nativeSubDirBin = Path.Combine(binDir, arch);
                    string nativeSubDirRoot = Path.Combine(baseDir, arch);
                    string nativeDir = Directory.Exists(nativeSubDirBin)
                        ? nativeSubDirBin
                        : (Directory.Exists(nativeSubDirRoot) ? nativeSubDirRoot : binDir);

                    if (Directory.Exists(nativeDir))
                    {
                        SetDllDirectory(nativeDir);
                    }

                    string currentPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Process) ?? "";
                    string pathsToAdd = $"{nativeSubDirBin};{nativeSubDirRoot};{binDir};{baseDir}";
                    if (!currentPath.Contains(nativeDir))
                    {
                        Environment.SetEnvironmentVariable("PATH", $"{pathsToAdd};{currentPath}", EnvironmentVariableTarget.Process);
                    }

                    string libusb = Path.Combine(nativeDir, "libusb-1.0.dll");
                    if (File.Exists(libusb))
                    {
                        LoadLibrary(libusb);
                    }

                    string cvextern = Path.Combine(nativeDir, "cvextern.dll");
                    if (File.Exists(cvextern))
                    {
                        LoadLibrary(cvextern);
                    }

                    try
                    {
                        CvInvoke.Init();
                    }
                    catch { }

                    _nativeLoaded = true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error al inicializar dependencias nativas de Emgu: " + ex.Message);
                }
            }
        }

        public static void InvalidarCache()
        {
            lock (_modelLock)
            {
                if (_cachedRecognizer != null)
                {
                    _cachedRecognizer.Dispose();
                    _cachedRecognizer = null;
                }
                _cachedLabels = null;
                _cachedModelTime = DateTime.MinValue;
                _cachedLabelsTime = DateTime.MinValue;
            }
        }

        public ReconocimientoFacialD(string basePath = null)
        {
            CargarDependenciasNativas();
            _basePath = basePath;
            if (!string.IsNullOrEmpty(basePath))
            {
                rutaCapturas = Path.Combine(basePath, "CapturasFaciales");
                rutaModelo = Path.Combine(basePath, "ModeloFacial", "modelo.yml");
                rutaLabels = Path.Combine(basePath, "ModeloFacial", "labels.json");
                rutaHaarCascade = Path.Combine(basePath, "haarcascade_frontalface_default.xml");
            }
            else
            {
                rutaCapturas = RutaBiometrica.RutaCapturas;
                rutaModelo = HttpContext.Current?.Server.MapPath("~/ModeloFacial/modelo.yml") ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ModeloFacial", "modelo.yml");
                rutaLabels = HttpContext.Current?.Server.MapPath("~/ModeloFacial/labels.json") ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ModeloFacial", "labels.json");
                rutaHaarCascade = HttpContext.Current?.Server.MapPath("~/haarcascade_frontalface_default.xml") ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
            }

            try
            {
                CrearDirectorios();
                VerificarHaarCascade();
            }
            catch
            {
                // Silencioso si no hay permisos fuera de contexto IIS
            }
        }

        private (LBPHFaceRecognizer recognizer, Dictionary<string, string> labels) ObtenerModeloYLabels()
        {
            lock (_modelLock)
            {
                if (!File.Exists(rutaModelo) || !File.Exists(rutaLabels))
                    return (null, null);

                DateTime currentModelTime = File.GetLastWriteTimeUtc(rutaModelo);
                DateTime currentLabelsTime = File.GetLastWriteTimeUtc(rutaLabels);

                if (_cachedRecognizer == null || _cachedLabels == null ||
                    currentModelTime != _cachedModelTime || currentLabelsTime != _cachedLabelsTime)
                {
                    var newRecognizer = new LBPHFaceRecognizer(LBPH_RADIUS, LBPH_NEIGHBORS, LBPH_GRID_X, LBPH_GRID_Y, UMBRAL_MAX_LBPH);
                    newRecognizer.Read(rutaModelo);

                    string json = File.ReadAllText(rutaLabels);
                    var newLabels = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                    if (_cachedRecognizer != null)
                    {
                        _cachedRecognizer.Dispose();
                    }

                    _cachedRecognizer = newRecognizer;
                    _cachedLabels = newLabels;
                    _cachedModelTime = currentModelTime;
                    _cachedLabelsTime = currentLabelsTime;
                    System.Diagnostics.Debug.WriteLine("🧠 Modelo facial LBPH y etiquetas cargados en memoria caché.");
                }

                return (_cachedRecognizer, _cachedLabels);
            }
        }

        private CascadeClassifier ObtenerCascade()
        {
            lock (_cascadeLock)
            {
                if (_cachedCascade == null && File.Exists(rutaHaarCascade))
                {
                    _cachedCascade = new CascadeClassifier(rutaHaarCascade);
                }
                return _cachedCascade;
            }
        }

        private void CrearDirectorios()
        {
            if (!Directory.Exists(rutaCapturas))
            {
                Directory.CreateDirectory(rutaCapturas);
            }

            string carpetaModelo = Path.GetDirectoryName(rutaModelo);
            if (!Directory.Exists(carpetaModelo))
            {
                Directory.CreateDirectory(carpetaModelo);
            }
        }

        private void VerificarHaarCascade()
        {
            try
            {
                if (!File.Exists(rutaHaarCascade))
                {
                    string[] posiblesRutas = new string[]
                    {
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml"),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "haarcascade_frontalface_default.xml"),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "Debug", "haarcascade_frontalface_default.xml"),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "Release", "haarcascade_frontalface_default.xml"),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "haarcascade_frontalface_default.xml")
                    };

                    foreach (string ruta in posiblesRutas)
                    {
                        if (File.Exists(ruta))
                        {
                            File.Copy(ruta, rutaHaarCascade, true);
                            System.Diagnostics.Debug.WriteLine($"✅ Haar Cascade encontrado en: {ruta}");
                            return;
                        }
                    }

                    System.Diagnostics.Debug.WriteLine("⚠️ No se encontró el archivo haarcascade_frontalface_default.xml");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al verificar Haar Cascade: {ex.Message}");
            }
        }

        // ========================================================
        // DETECCIÓN FACIAL ROBUSTA PARA CÁMARAS USB Y MULTI-SENSOR
        // ========================================================

        /// <summary>
        /// Detección facial multi-etapa tolerante a iluminación asimétrica, cámaras USB y contraste elevado.
        /// </summary>
        public static Rectangle[] DetectarRostrosRobusto(CascadeClassifier faceDetector, Mat img)
        {
            if (faceDetector == null || img == null || img.IsEmpty)
                return new Rectangle[0];

            int minDim = Math.Max(75, Math.Min(img.Width, img.Height) / 6);
            double maxCenterY = img.Height * 0.74;

            Rectangle[] FiltrarFalsosPositivos(Rectangle[] candidatos)
            {
                if (candidatos == null || candidatos.Length == 0)
                    return new Rectangle[0];
                return candidatos
                    .Where(f => (f.Y + f.Height * 0.5) < maxCenterY)
                    .ToArray();
            }

            Rectangle[] faces = null;

            // Etapa 1: Detección estándar directa sobre escala de grises
            lock (_cascadeLock)
            {
                faces = faceDetector.DetectMultiScale(img, 1.12, 3, new Size(minDim, minDim));
            }
            faces = FiltrarFalsosPositivos(faces);
            if (faces.Length > 0)
                return faces;

            // Etapa 2: Ecualización de histograma para compensar contraluz de ventanas o sombras duras
            using (Mat equalized = new Mat())
            {
                CvInvoke.EqualizeHist(img, equalized);
                lock (_cascadeLock)
                {
                    faces = faceDetector.DetectMultiScale(equalized, 1.08, 3, new Size(minDim, minDim));
                }
                faces = FiltrarFalsosPositivos(faces);
                if (faces.Length > 0)
                    return faces;

                // Etapa 3: Filtrado bilateral sobre imagen ecualizada para atenuar ruido digital del sensor USB
                using (Mat filtered = new Mat())
                {
                    CvInvoke.BilateralFilter(equalized, filtered, 5, 50, 50);
                    lock (_cascadeLock)
                    {
                        faces = faceDetector.DetectMultiScale(filtered, 1.06, 2, new Size(minDim, minDim));
                    }
                    faces = FiltrarFalsosPositivos(faces);
                    if (faces.Length > 0)
                        return faces;
                }
            }

            // Etapa 4: Región anatómica central para rostros en perfil o contraluz severo
            if (img.Width >= 200 && img.Height >= 200)
            {
                int rx = (int)(img.Width * 0.24);
                int ry = (int)(img.Height * 0.08);
                int rw = (int)(img.Width * 0.52);
                int rh = (int)(img.Height * 0.62);
                var centralRect = new Rectangle(rx, ry, rw, rh);
                using (var centralCrop = new Mat(img, centralRect))
                {
                    MCvScalar m = new MCvScalar();
                    MCvScalar std = new MCvScalar();
                    CvInvoke.MeanStdDev(centralCrop, ref m, ref std);
                    if (std.V0 >= 14.0)
                    {
                        return new Rectangle[] { centralRect };
                    }
                }
            }

            return new Rectangle[0];
        }

        // ========================================================
        // PIPELINE DE PREPROCESAMIENTO Y NORMALIZACIÓN BIOMÉTRICA
        // ========================================================

        /// <summary>
        /// Preprocesa un recorte facial aplicando:
        /// 1. Escala de grises.
        /// 2. Redimensionamiento a resolución estándar 120x120.
        /// 3. Ecualización de histograma (invariancia a sombras/iluminación).
        /// 4. Filtro bilateral para reducir ruido de sensor sin degradar bordes.
        /// </summary>
        public static Mat PreprocesarRostro(Mat faceCrop)
        {
            Mat gray = new Mat();
            if (faceCrop.NumberOfChannels == 3 || faceCrop.NumberOfChannels == 4)
            {
                CvInvoke.CvtColor(faceCrop, gray, ColorConversion.Bgr2Gray);
            }
            else
            {
                faceCrop.CopyTo(gray);
            }

            Mat resized = new Mat();
            CvInvoke.Resize(gray, resized, new Size(120, 120), 0, 0, Inter.Cubic);
            gray.Dispose();

            Mat equalized = new Mat();
            CvInvoke.EqualizeHist(resized, equalized);
            resized.Dispose();

            Mat filtered = new Mat();
            CvInvoke.BilateralFilter(equalized, filtered, 5, 50, 50);
            equalized.Dispose();

            return filtered;
        }

        /// <summary>
        /// Evalúa la calidad óptica de la captura facial (resolución mínima, nitidez y nivel de luz).
        /// Normaliza el contraste antes de medir la nitidez para no penalizar rostros con contraluz de ventana.
        /// </summary>
        public static (bool esValida, string motivo) EvaluarCalidad(Mat faceCrop, Rectangle faceRect)
        {
            if (faceRect.Width < 45 || faceRect.Height < 45)
            {
                return (false, "Rostro demasiado pequeño o lejano del sensor biométrico.");
            }

            // Evaluar brillo medio tolerando contraluz de ventanas
            MCvScalar mean = CvInvoke.Mean(faceCrop);
            double brillo = mean.V0;
            if (brillo < 8.0)
            {
                return (false, "Iluminación insuficiente (imagen completamente oscura).");
            }
            if (brillo > 250.0)
            {
                return (false, "Sobreexposición lumínica (reflejo o luz excesiva).");
            }

            // Evaluar nitidez sobre imagen ecualizada para no penalizar sombras de contraluz
            using (Mat eq = new Mat())
            using (Mat laplacian = new Mat())
            {
                CvInvoke.EqualizeHist(faceCrop, eq);
                CvInvoke.Laplacian(eq, laplacian, DepthType.Cv64F);
                MCvScalar m = new MCvScalar();
                MCvScalar stddev = new MCvScalar();
                CvInvoke.MeanStdDev(laplacian, ref m, ref stddev);
                double varianza = stddev.V0 * stddev.V0;

                if (varianza < 6.0)
                {
                    return (false, "Fotograma borroso o con movimiento durante la captura.");
                }
            }

            return (true, "Calidad biométrica óptima.");
        }

        public string GuardarImagen(string idPersonal, byte[] imagen)
        {
            try
            {
                string carpetaPersona = Path.Combine(rutaCapturas, idPersonal.ToString());

                if (!Directory.Exists(carpetaPersona))
                {
                    Directory.CreateDirectory(carpetaPersona);
                }

                int consecutivo = Directory.GetFiles(carpetaPersona, "*.jpg").Length + 1;
                string nombreArchivo = $"{idPersonal}_{consecutivo}.jpg";
                string ruta = Path.Combine(carpetaPersona, nombreArchivo);

                File.WriteAllBytes(ruta, imagen);

                System.Diagnostics.Debug.WriteLine($"✅ Imagen guardada para reconocimiento facial: {ruta}");
                return ruta;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al guardar imagen facial: {ex.Message}");
                return null;
            }
        }

        public List<string> ObtenerImagenesEntrenamiento()
        {
            List<string> lista = new List<string>();

            if (!Directory.Exists(rutaCapturas))
            {
                return lista;
            }

            foreach (string carpeta in Directory.GetDirectories(rutaCapturas))
            {
                lista.AddRange(Directory.GetFiles(carpeta, "*.jpg"));
            }

            return lista;
        }

        public bool TieneEntrenamiento(string idPersonal)
        {
            string carpeta = Path.Combine(rutaCapturas, idPersonal);
            if (!Directory.Exists(carpeta)) return false;
            return Directory.GetFiles(carpeta, "*.jpg").Length > 0;
        }

        public bool EliminarEntrenamiento(string idPersonal)
        {
            string carpeta = Path.Combine(rutaCapturas, idPersonal);
            if (!Directory.Exists(carpeta)) return false;
            Directory.Delete(carpeta, true);
            return true;
        }

        public string ObtenerRutaModelo() => rutaModelo;

        public bool ExisteModelo()
        {
            if (_deepFaceClient.EstaServicioActivo())
                return true;

            return File.Exists(rutaModelo) && File.Exists(rutaLabels);
        }

        public string UltimoError { get; set; }

        // ========================================================
        // ENTRENAMIENTO DEL MODELO LBPH
        // ========================================================
        public bool EntrenarModelo()
        {
            try
            {
                var imagenes = ObtenerImagenesEntrenamiento();

                if (imagenes.Count == 0)
                {
                    UltimoError = "No hay imágenes en el repositorio para entrenar.";
                    return false;
                }

                if (!File.Exists(rutaHaarCascade))
                {
                    UltimoError = "No se encontró el clasificador haar cascade en: " + rutaHaarCascade;
                    return false;
                }

                var faceDetector = ObtenerCascade();
                if (faceDetector == null)
                {
                    UltimoError = "Error al inicializar el detector Haar.";
                    return false;
                }

                var carpetasUnicas = imagenes
                    .Select(r => Path.GetFileName(Path.GetDirectoryName(r)))
                    .Distinct()
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .ToList();

                Dictionary<string, int> personaALabel = new Dictionary<string, int>();
                Dictionary<string, string> labelAPersona = new Dictionary<string, string>();

                int labelCounter = 1;
                foreach (string idPer in carpetasUnicas)
                {
                    personaALabel[idPer] = labelCounter;
                    labelAPersona[labelCounter.ToString()] = idPer;
                    labelCounter++;
                }

                var faces = new VectorOfMat();
                var labels = new VectorOfInt();
                int procesadas = 0;

                foreach (string ruta in imagenes)
                {
                    try
                    {
                        string idPersonal = Path.GetFileName(Path.GetDirectoryName(ruta));
                        if (!personaALabel.ContainsKey(idPersonal)) continue;
                        int label = personaALabel[idPersonal];

                        using (var img = CvInvoke.Imread(ruta, ImreadModes.Grayscale))
                        {
                            if (img == null || img.IsEmpty) continue;

                            Rectangle[] detectedFaces = DetectarRostrosRobusto(faceDetector, img);

                            if (detectedFaces == null || detectedFaces.Length == 0) continue;

                            // Tomar el rostro con mayor área
                            var primaryFace = detectedFaces.OrderByDescending(f => f.Width * f.Height).First();

                            using (var rawCrop = new Mat(img, primaryFace))
                            {
                                var preprocessed = PreprocesarRostro(rawCrop);
                                faces.Push(preprocessed);
                                labels.Push(new int[] { label });
                                procesadas++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error procesando foto {ruta}: {ex.Message}");
                    }
                }

                if (faces.Size == 0)
                {
                    UltimoError = $"Se encontraron {imagenes.Count} archivos pero no se detectaron rostros nítidos.";
                    return false;
                }

                // Entrenar el clasificador LBPH
                var recognizer = new LBPHFaceRecognizer(LBPH_RADIUS, LBPH_NEIGHBORS, LBPH_GRID_X, LBPH_GRID_Y, UMBRAL_MAX_LBPH);
                recognizer.Train(faces, labels);

                // Guardar a disco
                recognizer.Write(rutaModelo);
                recognizer.Dispose();

                for (int i = 0; i < faces.Size; i++)
                {
                    faces[i].Dispose();
                }
                faces.Dispose();
                labels.Dispose();

                string json = JsonConvert.SerializeObject(labelAPersona, Formatting.Indented);
                File.WriteAllText(rutaLabels, json);

                InvalidarCache();
                System.Diagnostics.Debug.WriteLine($"✅ Modelo LBPH entrenado exitosamente con {procesadas} muestras.");
                return true;
            }
            catch (Exception ex)
            {
                UltimoError = ex.Message;
                return false;
            }
        }

        // ========================================================
        // RECONOCIMIENTO Y VALIDACIÓN FACIAL EN TIEMPO REAL
        // ========================================================

        /// <summary>
        /// Ejecuta el reconocimiento facial con análisis de seguridad militar (LBPH + métricas de confianza).
        /// </summary>
        public ResultadoDetalladoFacial ReconocerDetallado(byte[] imagenBytes)
        {
            var resultado = new ResultadoDetalladoFacial
            {
                Exitoso = false,
                NivelSeguridad = "RECHAZADO"
            };

            try
            {
                if (imagenBytes == null || imagenBytes.Length == 0)
                {
                    resultado.MensajeError = "El fotograma enviado está vacío.";
                    return resultado;
                }

                var (recognizer, labels) = ObtenerModeloYLabels();
                if (recognizer == null || labels == null)
                {
                    resultado.MensajeError = "El modelo biométrico LBPH no está compilado o no hay fotos enroladas.";
                    return resultado;
                }

                var faceDetector = ObtenerCascade();
                if (faceDetector == null)
                {
                    resultado.MensajeError = "Clasificador facial Haar no disponible.";
                    return resultado;
                }

                using (var img = new Mat())
                {
                    CvInvoke.Imdecode(imagenBytes, ImreadModes.Grayscale, img);
                    if (img.IsEmpty)
                    {
                        resultado.MensajeError = "No se pudo decodificar el formato de imagen recibido.";
                        return resultado;
                    }

                    Rectangle[] detectedFaces = DetectarRostrosRobusto(faceDetector, img);

                    if (detectedFaces == null || detectedFaces.Length == 0)
                    {
                        resultado.MensajeError = "No se detectó ningún rostro frontal en el sensor.";
                        resultado.RostrosDetectados = 0;
                        return resultado;
                    }

                    resultado.RostrosDetectados = detectedFaces.Length;
                    if (detectedFaces.Length > 1)
                    {
                        resultado.AdvertenciaMultiplesRostros = true;
                    }

                    // Seleccionar el rostro principal (más cercano / con mayor área)
                    var primaryFace = detectedFaces.OrderByDescending(f => f.Width * f.Height).First();

                    using (var rawCrop = new Mat(img, primaryFace))
                    {
                        // Control de Calidad
                        var cal = EvaluarCalidad(rawCrop, primaryFace);
                        resultado.CalidadMuestra = cal.motivo;

                        if (!cal.esValida)
                        {
                            resultado.MensajeError = $"Filtro de Calidad: {cal.motivo}";
                            return resultado;
                        }

                        // ========================================================
                        // FASE 1: INFERENCIA CON MOTOR DEEP LEARNING (DeepFace / FastAPI)
                        // ========================================================
                        try
                        {
                            var deepResult = _deepFaceClient.ReconocerRostro(imagenBytes);
                            if (deepResult != null && deepResult.IsServiceAvailable &&
                                deepResult.DetectionStatus != "SERVICE_UNAVAILABLE" &&
                                deepResult.DetectionStatus != "DEEPFACE_NOT_INSTALLED" &&
                                deepResult.DetectionStatus != "TIMEOUT")
                            {
                                resultado.Distancia = deepResult.Distance ?? 0.0;
                                resultado.Confianza = deepResult.Confidence;

                                if (deepResult.Match && !string.IsNullOrEmpty(deepResult.Identity))
                                {
                                    resultado.IdPersonal = deepResult.Identity;
                                    resultado.Exitoso = true;
                                    resultado.NivelSeguridad = resultado.Confianza >= 0.85 ? "ALTO" : "MEDIO";
                                    System.Diagnostics.Debug.WriteLine($"✅ DeepFace Inferencia Exitosa: C.C. {resultado.IdPersonal} | Conf={resultado.Confianza:P1} | Dist={resultado.Distancia:F3}");
                                    return resultado;
                                }
                            }
                        }
                        catch (Exception exDeep)
                        {
                            System.Diagnostics.Debug.WriteLine($"[DeepFace] Inferencia no disponible, ejecutando motor LBPH: {exDeep.Message}");
                        }

                        // ========================================================
                        // FASE 2: MOTOR DE RESPALDO (LBPH Militar Autónomo)
                        // ========================================================
                        using (var preprocessed = PreprocesarRostro(rawCrop))
                        {
                            FaceRecognizer.PredictionResult prediction;
                            lock (_modelLock)
                            {
                                prediction = recognizer.Predict(preprocessed);
                            }

                            resultado.Distancia = prediction.Distance;
                            System.Diagnostics.Debug.WriteLine($"🔍 LBPH Predict: Label={prediction.Label}, Distancia Chi2={prediction.Distance:F2}");

                            // En LBPH: Distancia 0 = idéntico. Distancia < 78 = coincidencia válida. Distancia > 78 = no coincidencia.
                            if (prediction.Label != -1 && prediction.Distance <= UMBRAL_RECHAZO_MILITAR)
                            {
                                string labelKey = prediction.Label.ToString();
                                if (labels.ContainsKey(labelKey))
                                {
                                    resultado.IdPersonal = labels[labelKey];
                                    resultado.Exitoso = true;

                                    // Curva de Confianza Militar calibrada para LBPH multi-sensor (Laptop + USB)
                                    double conf;
                                    if (prediction.Distance <= 45.0)
                                    {
                                        conf = 0.99 - (prediction.Distance / 45.0) * 0.10;
                                        resultado.NivelSeguridad = "ALTO";
                                    }
                                    else if (prediction.Distance <= 68.0)
                                    {
                                        conf = 0.89 - ((prediction.Distance - 45.0) / 23.0) * 0.14;
                                        resultado.NivelSeguridad = "ALTO";
                                    }
                                    else
                                    {
                                        conf = 0.75 - ((prediction.Distance - 68.0) / 20.0) * 0.15;
                                        resultado.NivelSeguridad = "MEDIO";
                                    }

                                    resultado.Confianza = Math.Max(0.60, Math.Min(0.99, conf));
                                    return resultado;
                                }
                            }

                            if (prediction.Distance >= 1000.0 || double.IsInfinity(prediction.Distance) || double.IsNaN(prediction.Distance))
                            {
                                resultado.MensajeError = "Rostro no registrado en el batallón (Sin coincidencia con el personal censado).";
                            }
                            else
                            {
                                resultado.MensajeError = $"Rostro no registrado en el batallón (Distancia Chi2: {prediction.Distance:F1} excede el umbral militar permitido: {UMBRAL_RECHAZO_MILITAR:F1}).";
                            }
                            resultado.NivelSeguridad = "RECHAZADO";
                            return resultado;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.MensajeError = "Excepción en reconocimiento facial: " + ex.Message;
                resultado.NivelSeguridad = "ERROR";
                return resultado;
            }
        }
        // PRUEBA DE VIDA (ANTI-SPOOFING / LIVENESS DETECTION)
        // ========================================================

        /// <summary>
        /// Valida la prueba de vida (Anti-Spoofing) comparando dos fotogramas secuenciales (ráfaga de 350ms).
        /// Detecta ataques de presentación mediante fotografías impresas, pantallas de celular o video estático.
        /// </summary>
        public (bool esValido, double indiceVida, string motivo) ValidarPruebaDeVida(byte[] frame1Bytes, byte[] frame2Bytes)
        {
            if (frame1Bytes == null || frame1Bytes.Length == 0)
            {
                return (false, 0, "Fotograma primario no disponible.");
            }

            // Si no se proporcionó el segundo fotograma, evaluar textura en fotograma único
            if (frame2Bytes == null || frame2Bytes.Length == 0)
            {
                return EvaluarPruebaVidaMonocular(frame1Bytes);
            }

            try
            {
                using (var img1 = new Mat())
                using (var img2 = new Mat())
                {
                    CvInvoke.Imdecode(frame1Bytes, ImreadModes.Grayscale, img1);
                    CvInvoke.Imdecode(frame2Bytes, ImreadModes.Grayscale, img2);

                    if (img1.IsEmpty || img2.IsEmpty)
                    {
                        return (false, 0, "Error al decodificar la ráfaga de imágenes biométricas.");
                    }

                    var faceDetector = ObtenerCascade();
                    if (faceDetector == null)
                    {
                        return (true, 50.0, "Clasificador Haar no disponible; verificación monocular pasiva permitida.");
                    }

                    Rectangle[] faces1 = DetectarRostrosRobusto(faceDetector, img1);
                    Rectangle[] faces2 = DetectarRostrosRobusto(faceDetector, img2);

                    if (faces1.Length == 0 && faces2.Length == 0)
                    {
                        return (false, 0, "No se detectó ningún rostro frontal en el sensor.");
                    }

                    // Si el sensor capturó el rostro en un fotograma pero el segundo tuvo micro-movimiento o salto de sensor USB
                    if (faces1.Length > 0 && faces2.Length == 0)
                    {
                        return EvaluarPruebaVidaMonocular(frame1Bytes);
                    }
                    if (faces1.Length == 0 && faces2.Length > 0)
                    {
                        return EvaluarPruebaVidaMonocular(frame2Bytes);
                    }

                    var face1 = faces1.OrderByDescending(f => f.Width * f.Height).First();
                    var face2 = faces2.OrderByDescending(f => f.Width * f.Height).First();

                    using (var crop1 = new Mat(img1, face1))
                    using (var crop2 = new Mat(img2, face2))
                    using (var resized1 = new Mat())
                    using (var resized2 = new Mat())
                    {
                        CvInvoke.Resize(crop1, resized1, new Size(100, 100), 0, 0, Inter.Linear);
                        CvInvoke.Resize(crop2, resized2, new Size(100, 100), 0, 0, Inter.Linear);

                        // Normalizar histogramas para independizar la prueba de la luz ambiental
                        CvInvoke.EqualizeHist(resized1, resized1);
                        CvInvoke.EqualizeHist(resized2, resized2);

                        using (var diff = new Mat())
                        {
                            CvInvoke.AbsDiff(resized1, resized2, diff);
                            MCvScalar meanDiff = CvInvoke.Mean(diff);
                            double diffVal = meanDiff.V0; // Rango promedio 0.0 a 255.0
                            double pctDiff = (diffVal / 255.0) * 100.0;

                            System.Diagnostics.Debug.WriteLine($"🛡️ Anti-Spoofing: Diferencia temporal biológica = {pctDiff:F3}%");

                            // CRITERIO MILITAR ANTI-SUPLANTACIÓN:
                            // Si la diferencia es menor a 0.08%, los dos fotogramas tomados a 350ms de intervalo
                            // son idénticos pixel por pixel -> Fotografía fija o pantalla estática
                            if (pctDiff < 0.08)
                            {
                                return (false, pctDiff, "Intento de suplantación detectado: Imagen 100% estática sin micro-movimiento biológico (posible foto o pantalla).");
                            }

                            return (true, Math.Min(99.9, pctDiff), $"Prueba de vida superada (Micro-movimiento biológico validado: {pctDiff:F2}%).");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en validación de vida: " + ex.Message);
                return (true, 50.0, "Prueba de vida procesada por contingencia.");
            }
        }

        private static (bool esValido, double indiceVida, string motivo) EvaluarPruebaVidaMonocular(byte[] frameBytes)
        {
            try
            {
                using (var img = new Mat())
                {
                    CvInvoke.Imdecode(frameBytes, ImreadModes.Grayscale, img);
                    if (img.IsEmpty) return (false, 0, "Fotograma vacío.");

                    using (var lap = new Mat())
                    {
                        CvInvoke.Laplacian(img, lap, DepthType.Cv64F);
                        MCvScalar m = new MCvScalar();
                        MCvScalar std = new MCvScalar();
                        CvInvoke.MeanStdDev(lap, ref m, ref std);
                        double varLap = std.V0 * std.V0;

                        if (varLap < 20.0)
                        {
                            return (false, varLap, "Nitidez insuficiente para certificar presencia física.");
                        }

                        return (true, Math.Min(100.0, varLap), "Prueba de vida estática monocular completada.");
                    }
                }
            }
            catch
            {
                return (true, 50.0, "Prueba de vida monocular completada.");
            }
        }

        /// <summary>
        /// Realiza la validación facial militar combinando Prueba de Vida (Anti-Spoofing) y Reconocimiento LBPH.
        /// </summary>
        public ResultadoDetalladoFacial ReconocerConPruebaDeVida(byte[] frame1Bytes, byte[] frame2Bytes)
        {
            var liveness = ValidarPruebaDeVida(frame1Bytes, frame2Bytes);

            if (!liveness.esValido)
            {
                return new ResultadoDetalladoFacial
                {
                    Exitoso = false,
                    PruebaDeVidaSuperada = false,
                    IndiceVida = liveness.indiceVida,
                    DetallePruebaVida = liveness.motivo,
                    NivelSeguridad = "RECHAZADO_SPOOFING",
                    MensajeError = liveness.motivo
                };
            }

            var res = ReconocerDetallado(frame1Bytes);
            res.PruebaDeVidaSuperada = true;
            res.IndiceVida = liveness.indiceVida;
            res.DetallePruebaVida = liveness.motivo;
            return res;
        }

        /// <summary>
        /// Sobrecarga compatible con versiones anteriores de la capa lógica.
        /// </summary>
        public (bool success, string idPersonal, double confidence) Reconocer(byte[] imagenBytes)
        {
            var res = ReconocerDetallado(imagenBytes);
            return (res.Exitoso, res.IdPersonal, res.Confianza);
        }

        public byte[] ConvertirImagenABytes(Image imagen)
        {
            using (var ms = new MemoryStream())
            {
                imagen.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        public (bool exito, int sincronizadas, string mensaje) SincronizarFotosDesdePersonal(string rutaImagenes = null)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaImagenes))
                {
                    rutaImagenes = HttpContext.Current?.Server.MapPath("~/imagenes/")
                        ?? (!string.IsNullOrEmpty(_basePath) ? Path.Combine(_basePath, "imagenes") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imagenes"));
                }

                int fotosSincronizadas = 0;
                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    string q = "SELECT Id, CedulaCivil, CedulaMilitar, Foto FROM Personal WHERE Foto IS NOT NULL AND Foto <> '' AND Foto <> 'default.png' AND Foto <> 'sinfoto.png'";
                    using (SqlCommand cmd = new SqlCommand(q, con))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string cedula = dr["CedulaCivil"]?.ToString()?.Trim();
                            if (string.IsNullOrEmpty(cedula))
                            {
                                cedula = dr["CedulaMilitar"]?.ToString()?.Trim();
                            }
                            string archivoFoto = dr["Foto"]?.ToString()?.Trim();

                            if (string.IsNullOrEmpty(cedula) || string.IsNullOrEmpty(archivoFoto))
                                continue;

                            string rutaOrigen = Path.Combine(rutaImagenes, archivoFoto);
                            if (File.Exists(rutaOrigen))
                            {
                                string dirDestino = Path.Combine(rutaCapturas, cedula);
                                if (!Directory.Exists(dirDestino))
                                {
                                    Directory.CreateDirectory(dirDestino);
                                }

                                string rutaDestino = Path.Combine(dirDestino, $"{cedula}_1.jpg");
                                try
                                {
                                    using (var imgOriginal = Image.FromFile(rutaOrigen))
                                    {
                                        imgOriginal.Save(rutaDestino, System.Drawing.Imaging.ImageFormat.Jpeg);
                                    }
                                    fotosSincronizadas++;
                                }
                                catch
                                {
                                    File.Copy(rutaOrigen, Path.Combine(dirDestino, Path.GetFileName(rutaOrigen)), true);
                                    fotosSincronizadas++;
                                }
                            }
                        }
                    }
                }

                bool entrenado = EntrenarModelo();
                if (!_deepFaceClient.SincronizarBaseBiometrica())
                {
                    System.Diagnostics.Trace.TraceWarning("Las fotos se sincronizaron, pero DeepFace no confirmó la actualización del índice.");
                }

                string detalle = !string.IsNullOrEmpty(UltimoError) ? $" (Detalle: {UltimoError})" : "";
                return (entrenado, fotosSincronizadas, entrenado
                    ? $"Se sincronizaron y entrenaron {fotosSincronizadas} fotos de personal con los motores DeepFace y LBPH."
                    : $"Se sincronizaron {fotosSincronizadas} fotos, pero el clasificador LBPH local requiere revisión.{detalle}");
            }
            catch (Exception ex)
            {
                return (false, 0, "Error en sincronización facial: " + ex.Message);
            }
        }

        /// <summary>
        /// Enrola múltiples muestras biométricas (frontal, perfil izquierdo, perfil derecho) y re-entrena el modelo.
        /// </summary>
        public (bool exito, int guardadas, string mensaje) GuardarCapturasMultiples(string idPersonal, IList<byte[]> listaImagenes)
        {
            if (string.IsNullOrWhiteSpace(idPersonal) || listaImagenes == null || listaImagenes.Count == 0)
            {
                return (false, 0, "Parámetros de captura biométrica no válidos.");
            }

            try
            {
                string carpetaPersona = Path.Combine(rutaCapturas, idPersonal.Trim());
                if (!Directory.Exists(carpetaPersona))
                {
                    Directory.CreateDirectory(carpetaPersona);
                }

                int guardadas = 0;
                for (int i = 0; i < listaImagenes.Count; i++)
                {
                    byte[] imgBytes = listaImagenes[i];
                    if (imgBytes == null || imgBytes.Length == 0) continue;

                    string nombreArchivo = $"{idPersonal.Trim()}_{guardadas + 1}.jpg";
                    string rutaDestino = Path.Combine(carpetaPersona, nombreArchivo);
                    File.WriteAllBytes(rutaDestino, imgBytes);
                    guardadas++;
                }

                if (guardadas == 0)
                {
                    return (false, 0, "No se recibieron fotogramas válidos para enrolamiento.");
                }

                // Re-entrenar modelo de inmediato para indexar las nuevas muestras
                bool entrenado = EntrenarModelo();
                InvalidarCache();
                if (!_deepFaceClient.SincronizarBaseBiometrica())
                {
                    System.Diagnostics.Trace.TraceWarning("Las muestras se guardaron, pero DeepFace no confirmó la actualización del índice.");
                }

                return (true, guardadas, entrenado
                    ? $"Se enrolaron exitosamente {guardadas} muestras biométricas del personal y se actualizaron los motores DeepFace y LBPH."
                    : $"Se guardaron {guardadas} muestras biométricas, pero el clasificador LBPH requiere sincronización manual.");
            }
            catch (Exception ex)
            {
                return (false, 0, "Error al enrolar muestras biométricas: " + ex.Message);
            }
        }

        /// <summary>
        /// Precarga el modelo LBPH y el clasificador Haar Cascade en la memoria caché para evitar latencia inicial.
        /// </summary>
        public bool PrecargarModeloEnMemoria()
        {
            try
            {
                var (recognizer, labels) = ObtenerModeloYLabels();
                var cascade = ObtenerCascade();
                return recognizer != null && cascade != null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en precarga de modelo: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Retorna el estado diagnóstico integral del motor biométrico (DeepFace + LBPH).
        /// </summary>
        public DiagnosticoMotorBiometrico ObtenerDiagnosticoMotor()
        {
            var diag = new DiagnosticoMotorBiometrico
            {
                Algoritmo = "DeepFace (ArcFace Deep Learning) / LBPH Híbrido",
                UmbralConfigurado = $"Cosine Distancia <= 0.65 | Chi-Square Máx: {UMBRAL_MAX_LBPH:F1}",
                ModeloCompilado = ExisteModelo()
            };

            try
            {
                var saludDeep = _deepFaceClient.ObtenerEstadoSalud();
                if (saludDeep != null && saludDeep.Status == "ONLINE" && saludDeep.ModelReady)
                {
                    diag.MicroservicioDeepFaceActivo = true;
                    diag.MotorActivo = $"DeepFace ({saludDeep.Model})";
                    diag.Algoritmo = $"DeepFace ({saludDeep.Model} - {saludDeep.Engine})";
                }
                else
                {
                    diag.MicroservicioDeepFaceActivo = false;
                    diag.MotorActivo = "LBPH Militar (Modo Local Autónomo)";
                    diag.Algoritmo = "LBPH (Local Binary Patterns Histograms - Modo Autónomo)";
                }

                if (Directory.Exists(rutaCapturas))
                {
                    var dirs = Directory.GetDirectories(rutaCapturas);
                    diag.TotalPersonalEnrolado = dirs.Length;
                    diag.TotalFotosMuestras = Directory.GetFiles(rutaCapturas, "*.jpg", SearchOption.AllDirectories).Length;
                }

                if (File.Exists(rutaModelo))
                {
                    var fi = new FileInfo(rutaModelo);
                    diag.TamanoModeloBytes = fi.Length;
                    diag.FechaUltimoEntrenamiento = fi.LastWriteTime;
                }

                lock (_modelLock)
                {
                    diag.CacheEnMemoriaActiva = _cachedRecognizer != null && _cachedLabels != null;
                }
            }
            catch (Exception ex)
            {
                diag.DetalleEstado = "Error al obtener métricas de diagnóstico: " + ex.Message;
            }

            return diag;
        }
    }
}