using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;

namespace ProyectoIndividual.Logica
{
    public class ReconocimientoFacialL
    {
        private readonly ReconocimientoFacialD datos;

        public ReconocimientoFacialL(string basePath = null)
        {
            datos = new ReconocimientoFacialD(basePath);
        }

        public bool GuardarCaptura(string documento, byte[] imagen)
        {
            try
            {
                string resultado = datos.GuardarImagen(documento, imagen);
                return !string.IsNullOrEmpty(resultado);
            }
            catch
            {
                return false;
            }
        }

        public bool PersonaEntrenada(string documento)
        {
            return datos.TieneEntrenamiento(documento);
        }

        public List<string> ObtenerImagenes()
        {
            return datos.ObtenerImagenesEntrenamiento();
        }

        public bool EliminarEntrenamiento(string documento)
        {
            return datos.EliminarEntrenamiento(documento);
        }

        public string RutaModelo()
        {
            return datos.ObtenerRutaModelo();
        }

        public bool ModeloEntrenado()
        {
            return datos.ExisteModelo();
        }

        // ===== NUEVO MÉTODO: Inicializar modelo con fotos existentes =====
        public ValidacionBiometrica InicializarModeloConFotosExistentes()
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();

            try
            {
                // Verificar si hay fotos en la carpeta
                var imagenes = datos.ObtenerImagenesEntrenamiento();

                if (imagenes.Count == 0)
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = "No hay fotos disponibles para entrenar el modelo. " +
                                       "Debes registrar personal con fotos primero.";
                    return resultado;
                }

                System.Diagnostics.Debug.WriteLine($"📸 Entrenando modelo con {imagenes.Count} fotos...");

                // Entrenar el modelo con las fotos existentes
                bool exito = datos.EntrenarModelo();

                resultado.Exitoso = exito;
                resultado.Mensaje = exito ?
                    $"✅ Modelo entrenado correctamente con {imagenes.Count} fotos." :
                    "❌ No se pudo entrenar el modelo. Verifica que las fotos sean válidas y contengan rostros.";
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ Error al inicializar modelo: {ex.Message}");
            }

            return resultado;
        }

        public ValidacionBiometrica EntrenarModelo()
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();

            try
            {
                bool exito = datos.EntrenarModelo();

                resultado.Exitoso = exito;
                resultado.Mensaje = exito ?
                    "✅ Modelo entrenado correctamente." :
                    "❌ No se pudo entrenar el modelo. Verifica que haya imágenes en la carpeta CapturasFaciales.";
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
            }

            return resultado;
        }

        public ValidacionBiometrica Reconocer(string documento, byte[] imagen)
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();

            try
            {
                // Verificar que el modelo existe
                if (!datos.ExisteModelo())
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = "El modelo facial no está entrenado. " +
                                       "Registra personal con fotos o entrena el modelo manualmente.";
                    return resultado;
                }

                var (success, idPersonal, confidence) = datos.Reconocer(imagen);

                if (success)
                {
                    resultado.Exitoso = true;
                    resultado.Documento = idPersonal;
                    resultado.Confianza = confidence;

                    if (!string.IsNullOrEmpty(documento))
                    {
                        resultado.Coincide = idPersonal == documento;
                        resultado.Mensaje = resultado.Coincide
                            ? $"✅ Reconocimiento exitoso. Coincidencia: {confidence:P2}"
                            : $"❌ No coincide. Se esperaba {documento}, se obtuvo {idPersonal}";
                    }
                    else
                    {
                        resultado.Coincide = true;
                        resultado.Mensaje = $"✅ Reconocimiento exitoso: {idPersonal} ({confidence:P2} de coincidencia)";
                    }
                }
                else
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = "❌ No se pudo hacer coincidir el rostro con personal registrado.";
                }
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
                System.Diagnostics.Debug.WriteLine($"❌ Error al reconocer: {ex.Message}");
            }

            return resultado;
        }

        public ValidacionBiometrica ReconocerRostroEnVivo(byte[] imagen)
        {
            return Reconocer(null, imagen);
        }

        public ValidacionBiometrica SincronizarYEntrenarConFotosPersonal(string rutaImagenes = null)
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();
            try
            {
                ReconocimientoFacialD.CargarDependenciasNativas();
                var res = datos.SincronizarFotosDesdePersonal(rutaImagenes);
                resultado.Exitoso = res.exito;
                resultado.Mensaje = res.mensaje;
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = "Error al sincronizar fotos de personal: " + ex.Message;
            }
            return resultado;
        }

        public ValidacionBiometrica GuardarYEntrenar(string documento, byte[] imagen)
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();

            try
            {
                // Guardar la captura
                bool guardado = GuardarCaptura(documento, imagen);

                if (!guardado)
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = "No se pudo guardar la captura facial.";
                    return resultado;
                }

                // Re-entrenar el modelo
                bool exito = datos.EntrenarModelo();

                resultado.Exitoso = exito;
                resultado.Documento = documento;
                resultado.Mensaje = exito ?
                    "✅ Captura guardada y modelo re-entrenado correctamente." :
                    "⚠️ Captura guardada pero no se pudo re-entrenar el modelo.";
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
            }

            return resultado;
        }
    }
}