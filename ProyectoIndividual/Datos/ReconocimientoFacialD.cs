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

namespace ProyectoIndividual.Datos
{
    public class ReconocimientoFacialD
    {
        private readonly string _basePath;
        private readonly string rutaCapturas;
        private readonly string rutaModelo;
        private readonly string rutaLabels;
        private readonly string rutaHaarCascade;

        // ===== CACHÉ EN MEMORIA PARA PREDECIR SIN LECTURAS REDUNDANTES DE DISCO =====
        private static readonly object _modelLock = new object();
        private static EigenFaceRecognizer _cachedRecognizer;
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

                    // Pre-cargar proactivamente libusb-1.0 y cvextern mediante LoadLibrary para resolver enlaces nativos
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
                rutaCapturas = HttpContext.Current?.Server.MapPath("~/CapturasFaciales/") ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CapturasFaciales");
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
                // Manejar de forma segura si no se tienen permisos en AppDomain.BaseDirectory fuera de IIS
            }
        }

        private (EigenFaceRecognizer recognizer, Dictionary<string, string> labels) ObtenerModeloYLabels()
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
                    var newRecognizer = new EigenFaceRecognizer();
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
                    System.Diagnostics.Debug.WriteLine("🧠 Modelo facial y etiquetas cargados en memoria caché.");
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
                    // Buscar en la carpeta de Emgu.CV instalada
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
                else
                {
                    System.Diagnostics.Debug.WriteLine("✅ Haar Cascade encontrado en: " + rutaHaarCascade);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al verificar Haar Cascade: {ex.Message}");
            }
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

                // Guardar la imagen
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

        public List<string> ObtenerImagenesPersona(string idPersonal)
        {
            string carpeta = Path.Combine(rutaCapturas, idPersonal);

            if (!Directory.Exists(carpeta))
                return new List<string>();

            return Directory.GetFiles(carpeta, "*.jpg").ToList();
        }

        public bool TieneEntrenamiento(string idPersonal)
        {
            string carpeta = Path.Combine(rutaCapturas, idPersonal);

            if (!Directory.Exists(carpeta))
                return false;

            return Directory.GetFiles(carpeta, "*.jpg").Length > 0;
        }

        public bool EliminarEntrenamiento(string idPersonal)
        {
            string carpeta = Path.Combine(rutaCapturas, idPersonal);

            if (!Directory.Exists(carpeta))
                return false;

            Directory.Delete(carpeta, true);
            return true;
        }

        public string ObtenerRutaModelo()
        {
            return rutaModelo;
        }

        public bool ExisteModelo()
        {
            return File.Exists(rutaModelo) && File.Exists(rutaLabels);
        }

        public string UltimoError { get; set; }

        public bool EntrenarModelo()
        {
            try
            {
                var imagenes = ObtenerImagenesEntrenamiento();

                if (imagenes.Count == 0)
                {
                    UltimoError = "No hay imágenes para entrenar";
                    System.Diagnostics.Debug.WriteLine("❌ No hay imágenes para entrenar");
                    return false;
                }

                if (!File.Exists(rutaHaarCascade))
                {
                    UltimoError = "No se encontró archivo haar cascade en: " + rutaHaarCascade;
                    System.Diagnostics.Debug.WriteLine("❌ No se encontró haarcascade_frontalface_default.xml");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"📸 Procesando {imagenes.Count} imágenes...");

                var faceDetector = new CascadeClassifier(rutaHaarCascade);

                // Crear mapa dinámico de carpetas (soporta identificadores de texto y numéricos)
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
                        string carpeta = Path.GetDirectoryName(ruta);
                        string idPersonal = Path.GetFileName(carpeta);

                        if (!personaALabel.ContainsKey(idPersonal))
                        {
                            continue;
                        }

                        int label = personaALabel[idPersonal];

                        using (var img = CvInvoke.Imread(ruta, ImreadModes.Grayscale))
                        {
                            if (img == null || img.IsEmpty)
                            {
                                System.Diagnostics.Debug.WriteLine($"⚠️ No se pudo cargar: {Path.GetFileName(ruta)}");
                                continue;
                            }

                            // Detectar rostros
                            var detectedFaces = faceDetector.DetectMultiScale(img, 1.1, 3, new Size(20, 20));

                            if (detectedFaces.Length == 0)
                            {
                                System.Diagnostics.Debug.WriteLine($"⚠️ No se detectó rostro en: {Path.GetFileName(ruta)}");
                                continue;
                            }

                            foreach (var face in detectedFaces)
                            {
                                using (var faceImage = new Mat(img, face))
                                using (var resized = new Mat())
                                {
                                    CvInvoke.Resize(faceImage, resized, new Size(100, 100), 0, 0, Inter.Cubic);
                                    faces.Push(resized);
                                    labels.Push(new int[] { label });
                                    procesadas++;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Error procesando {ruta}: {ex.Message}");
                    }
                }

                if (faces.Size == 0)
                {
                    UltimoError = $"Se encontraron {imagenes.Count} imágenes pero el clasificador Haar no detectó ningún rostro frontal en ellas.";
                    System.Diagnostics.Debug.WriteLine("❌ No se detectaron rostros en ninguna imagen");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"✅ {procesadas} rostros procesados de {imagenes.Count} imágenes");

                var recognizer = new EigenFaceRecognizer(80, 5000);
                recognizer.Train(faces, labels);

                // Guardar el modelo
                recognizer.Write(rutaModelo);

                // Guardar las etiquetas mapeadas en JSON
                string json = JsonConvert.SerializeObject(labelAPersona, Formatting.Indented);
                File.WriteAllText(rutaLabels, json);

                // Invalidar caché en memoria para que la próxima predicción cargue el nuevo modelo
                InvalidarCache();

                System.Diagnostics.Debug.WriteLine("✅ Modelo entrenado correctamente");
                return true;
            }
            catch (Exception ex)
            {
                UltimoError = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ Error al entrenar modelo: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return false;
            }
        }

        // ===== MÉTODO DE RECONOCIMIENTO OPTIMIZADO CON CACHÉ EN MEMORIA =====
        public (bool success, string idPersonal, double confidence) Reconocer(byte[] imagenBytes)
        {
            try
            {
                if (imagenBytes == null || imagenBytes.Length == 0)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Array de imagen nulo o vacío");
                    return (false, null, 0);
                }

                var (recognizer, labels) = ObtenerModeloYLabels();
                if (recognizer == null || labels == null)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Faltan archivos o modelo no disponible para reconocimiento");
                    return (false, null, 0);
                }

                var faceDetector = ObtenerCascade();
                if (faceDetector == null)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Faltan archivos de clasificador Haar");
                    return (false, null, 0);
                }

                // Decodificar imagen directamente desde bytes en memoria
                using (var img = new Mat())
                {
                    CvInvoke.Imdecode(imagenBytes, ImreadModes.Grayscale, img);

                    if (img.IsEmpty)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ No se pudo decodificar la imagen desde bytes");
                        return (false, null, 0);
                    }

                    Rectangle[] detectedFaces;
                    lock (_cascadeLock)
                    {
                        detectedFaces = faceDetector.DetectMultiScale(img, 1.1, 3, new Size(20, 20));
                    }

                    if (detectedFaces == null || detectedFaces.Length == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("❌ No se detectó ningún rostro en la toma");
                        return (false, null, 0);
                    }

                    foreach (var face in detectedFaces)
                    {
                        try
                        {
                            using (var faceImage = new Mat(img, face))
                            using (var resized = new Mat())
                            {
                                CvInvoke.Resize(faceImage, resized, new Size(100, 100), 0, 0, Inter.Cubic);

                                // Realizar el reconocimiento con bloqueo de concurrencia seguro
                                FaceRecognizer.PredictionResult result;
                                lock (_modelLock)
                                {
                                    result = recognizer.Predict(resized);
                                }

                                System.Diagnostics.Debug.WriteLine($"🔍 Predict: Label={result.Label}, Distance={result.Distance}");

                                if (result.Label != -1 && result.Distance < 5000)
                                {
                                    string labelKey = result.Label.ToString();
                                    if (labels.ContainsKey(labelKey))
                                    {
                                        string idPersonal = labels[labelKey];
                                        double confidence = 1.0 - (result.Distance / 5000.0);
                                        confidence = Math.Max(0, Math.Min(1, confidence));

                                        System.Diagnostics.Debug.WriteLine($"✅ Rostro reconocido: {idPersonal}, Confianza: {confidence:P2}");
                                        return (true, idPersonal, confidence);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"❌ Error procesando rostro: {ex.Message}");
                        }
                    }
                }

                System.Diagnostics.Debug.WriteLine("❌ No se pudo hacer coincidir el rostro");
                return (false, null, 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al reconocer: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return (false, null, 0);
            }
        }

        public byte[] ConvertirImagenABytes(Image imagen)
        {
            using (var ms = new MemoryStream())
            {
                imagen.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Sincroniza todas las fotos de personas registradas en la base de datos de Personal
        /// hacia el directorio de entrenamiento biométrico y entrena el modelo automáticamente.
        /// </summary>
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
                string detalle = !string.IsNullOrEmpty(UltimoError) ? $" (Detalle: {UltimoError})" : "";
                return (entrenado, fotosSincronizadas, entrenado 
                    ? $"Se sincronizaron y entrenaron {fotosSincronizadas} fotos de personal correctamente."
                    : $"Se sincronizaron {fotosSincronizadas} fotos, pero no se pudo compilar el modelo.{detalle}");
            }
            catch (Exception ex)
            {
                return (false, 0, "Error en sincronización facial: " + ex.Message);
            }
        }
    }
}