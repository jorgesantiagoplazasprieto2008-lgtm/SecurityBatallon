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
                    resultado.Mensaje = "El modelo facial LBPH no está compilado. " +
                                       "Registra personal con fotos o entrena el modelo manualmente.";
                    return resultado;
                }

                var det = datos.ReconocerDetallado(imagen);

                resultado.Distancia = det.Distancia;
                resultado.NivelSeguridad = det.NivelSeguridad;
                resultado.RostrosDetectados = det.RostrosDetectados;
                resultado.AdvertenciaMultiplesRostros = det.AdvertenciaMultiplesRostros;
                resultado.CalidadMuestra = det.CalidadMuestra;

                if (det.Exitoso && !string.IsNullOrEmpty(det.IdPersonal))
                {
                    resultado.Exitoso = true;
                    resultado.Documento = det.IdPersonal;
                    resultado.Confianza = det.Confianza;

                    string advertencia = det.AdvertenciaMultiplesRostros
                        ? " [ALERTA: Se detectaron múltiples rostros en el sensor]"
                        : "";

                    if (!string.IsNullOrEmpty(documento))
                    {
                        resultado.Coincide = det.IdPersonal == documento;
                        resultado.Mensaje = resultado.Coincide
                            ? $"✅ Reconocimiento militar exitoso (Nivel {det.NivelSeguridad}). Coincidencia: {det.Confianza:P1}{advertencia}"
                            : $"❌ Discrepancia biométrica. Se esperaba {documento}, pero el sensor detectó {det.IdPersonal}{advertencia}";
                    }
                    else
                    {
                        resultado.Coincide = true;
                        resultado.Mensaje = $"✅ Personal identificado: C.C. {det.IdPersonal} ({det.Confianza:P1} de coincidencia, Nivel {det.NivelSeguridad}){advertencia}";
                    }
                }
                else
                {
                    resultado.Exitoso = false;
                    resultado.Coincide = false;
                    resultado.Mensaje = !string.IsNullOrEmpty(det.MensajeError)
                        ? det.MensajeError
                        : "❌ Rostro no identificado en el censo biométrico del batallón.";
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

        public ValidacionBiometrica ReconocerRostroEnVivoConPruebaVida(byte[] frame1, byte[] frame2)
        {
            ValidacionBiometrica resultado = new ValidacionBiometrica();

            try
            {
                if (!datos.ExisteModelo())
                {
                    resultado.Exitoso = false;
                    resultado.Mensaje = "El modelo facial LBPH no está compilado. Registre personal o sincronice fotos.";
                    return resultado;
                }

                var det = datos.ReconocerConPruebaDeVida(frame1, frame2);

                resultado.Distancia = det.Distancia;
                resultado.NivelSeguridad = det.NivelSeguridad;
                resultado.RostrosDetectados = det.RostrosDetectados;
                resultado.AdvertenciaMultiplesRostros = det.AdvertenciaMultiplesRostros;
                resultado.CalidadMuestra = det.CalidadMuestra;
                resultado.PruebaDeVidaSuperada = det.PruebaDeVidaSuperada;
                resultado.IndiceVida = det.IndiceVida;
                resultado.DetallePruebaVida = det.DetallePruebaVida;

                if (!det.PruebaDeVidaSuperada)
                {
                    resultado.Exitoso = false;
                    resultado.Coincide = false;
                    resultado.Mensaje = det.MensajeError;
                    return resultado;
                }

                if (det.Exitoso && !string.IsNullOrEmpty(det.IdPersonal))
                {
                    resultado.Exitoso = true;
                    resultado.Documento = det.IdPersonal;
                    resultado.Confianza = det.Confianza;
                    resultado.Coincide = true;

                    string advertencia = det.AdvertenciaMultiplesRostros
                        ? " [ALERTA: Se detectaron múltiples rostros en el sensor]"
                        : "";

                    resultado.Mensaje = $"✅ Personal identificado: C.C. {det.IdPersonal} ({det.Confianza:P1} coincidencia, Nivel {det.NivelSeguridad}, Vida: {det.IndiceVida:F1}%){advertencia}";
                }
                else
                {
                    resultado.Exitoso = false;
                    resultado.Coincide = false;
                    resultado.Mensaje = !string.IsNullOrEmpty(det.MensajeError)
                        ? det.MensajeError
                        : "❌ Rostro no identificado en el censo biométrico del batallón.";
                }
            }
            catch (Exception ex)
            {
                resultado.Exitoso = false;
                resultado.Mensaje = ex.Message;
            }

            return resultado;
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

        public (bool exito, int guardadas, string mensaje) GuardarCapturasMultiples(string documento, IList<byte[]> listaImagenes)
        {
            try
            {
                ReconocimientoFacialD.CargarDependenciasNativas();
                return datos.GuardarCapturasMultiples(documento, listaImagenes);
            }
            catch (Exception ex)
            {
                return (false, 0, "Error al enrolar capturas múltiples: " + ex.Message);
            }
        }

        public bool PrecargarModelo()
        {
            try
            {
                return datos.PrecargarModeloEnMemoria();
            }
            catch
            {
                return false;
            }
        }

        public DiagnosticoMotorBiometrico ObtenerDiagnosticoMotor()
        {
            try
            {
                return datos.ObtenerDiagnosticoMotor();
            }
            catch (Exception ex)
            {
                return new DiagnosticoMotorBiometrico
                {
                    DetalleEstado = "Error al obtener diagnóstico: " + ex.Message
                };
            }
        }

        public void InvalidarCache()
        {
            ReconocimientoFacialD.InvalidarCache();
        }
    }
}