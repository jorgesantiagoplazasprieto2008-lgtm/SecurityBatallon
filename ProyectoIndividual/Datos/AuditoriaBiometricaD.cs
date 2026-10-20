using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.Hosting;

namespace ProyectoIndividual.Datos
{
    /// <summary>
    /// Capa de Datos para la Auditoría Biométrica Forense y Custodia de Evidencias Fotográficas.
    /// Registra los eventos de control facial, scores Chi-Square, pruebas de vida y preserva los fotogramas del sensor.
    /// </summary>
    public class AuditoriaBiometricaD
    {
        private readonly string rutaBase;

        public AuditoriaBiometricaD(string customBasePath = null)
        {
            if (!string.IsNullOrEmpty(customBasePath))
            {
                rutaBase = customBasePath;
            }
            else if (HostingEnvironment.IsHosted)
            {
                rutaBase = HostingEnvironment.MapPath("~/");
            }
            else
            {
                rutaBase = AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        /// <summary>
        /// Guarda el fotograma en la carpeta forense segura bajo custodia temporal organizada por fecha.
        /// Retorna la ruta relativa para su posterior consulta y visualización.
        /// </summary>
        public string GuardarEvidenciaForense(byte[] imagenBytes, string tipoResultado, string documento)
        {
            if (imagenBytes == null || imagenBytes.Length == 0)
                return null;

            try
            {
                string fechaSubdir = DateTime.Now.ToString("yyyy-MM-dd");
                string dirEvidencia = Path.Combine(rutaBase, "EvidenciaForense", fechaSubdir);

                if (!Directory.Exists(dirEvidencia))
                {
                    Directory.CreateDirectory(dirEvidencia);
                }

                string docLimpio = string.IsNullOrWhiteSpace(documento) ? "DESCONOCIDO" : documento.Trim().Replace(" ", "_");
                string tipoLimpio = string.IsNullOrWhiteSpace(tipoResultado) ? "EVT" : tipoResultado.Trim().ToUpper();
                string timestamp = DateTime.Now.ToString("HHmmss_fff");
                string guid = Guid.NewGuid().ToString("N").Substring(0, 6);

                string nombreArchivo = $"{tipoLimpio}_{docLimpio}_{timestamp}_{guid}.jpg";
                string rutaCompleta = Path.Combine(dirEvidencia, nombreArchivo);

                File.WriteAllBytes(rutaCompleta, imagenBytes);

                // Ruta relativa con forward slashes para navegador / web
                return $"EvidenciaForense/{fechaSubdir}/{nombreArchivo}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuditoriaBiometricaD] Error al guardar evidencia forense: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Registra un evento forense biométrico completo en la tabla dbo.AuditoriaBiometrica.
        /// </summary>
        public int RegistrarAuditoria(AuditoriaBiometrica evento)
        {
            if (evento == null) return -1;

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                // Resolver IdPersonal si no viene provisto pero se tiene el documento
                if (!evento.IdPersonal.HasValue && !string.IsNullOrWhiteSpace(evento.DocumentoEvaluado))
                {
                    string sqlPersonal = "SELECT TOP 1 Id FROM dbo.Personal WHERE CedulaCivil = @doc OR CedulaMilitar = @doc";
                    using (SqlCommand cmdPer = new SqlCommand(sqlPersonal, con))
                    {
                        cmdPer.Parameters.AddWithValue("@doc", evento.DocumentoEvaluado.Trim());
                        object resId = cmdPer.ExecuteScalar();
                        if (resId != null && resId != DBNull.Value)
                        {
                            evento.IdPersonal = Convert.ToInt32(resId);
                        }
                    }
                }

                string query = @"
                    INSERT INTO dbo.AuditoriaBiometrica 
                    (
                        Fecha, IdUsuarioOperador, DocumentoEvaluado, IdPersonal, 
                        MetodoValidacion, ResultadoValidacion, PruebaDeVidaSuperada, IndiceVida, 
                        DetallePruebaVida, DistanciaChi2, ConfianzaBiometrica, NivelSeguridad, 
                        RostrosDetectados, AdvertenciaMultiplesRostros, RutaEvidenciaFoto, 
                        IpTerminal, Observaciones
                    )
                    VALUES 
                    (
                        @Fecha, @IdUsuarioOperador, @DocumentoEvaluado, @IdPersonal, 
                        @MetodoValidacion, @ResultadoValidacion, @PruebaDeVidaSuperada, @IndiceVida, 
                        @DetallePruebaVida, @DistanciaChi2, @ConfianzaBiometrica, @NivelSeguridad, 
                        @RostrosDetectados, @AdvertenciaMultiplesRostros, @RutaEvidenciaFoto, 
                        @IpTerminal, @Observaciones
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Fecha", evento.Fecha == default(DateTime) ? DateTime.Now : evento.Fecha);
                    cmd.Parameters.AddWithValue("@IdUsuarioOperador", evento.IdUsuarioOperador > 0 ? evento.IdUsuarioOperador : 1);
                    cmd.Parameters.AddWithValue("@DocumentoEvaluado", (object)evento.DocumentoEvaluado ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IdPersonal", (object)evento.IdPersonal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MetodoValidacion", evento.MetodoValidacion ?? "FACIAL_LBPH");
                    cmd.Parameters.AddWithValue("@ResultadoValidacion", evento.ResultadoValidacion ?? "DESCONOCIDO");
                    cmd.Parameters.AddWithValue("@PruebaDeVidaSuperada", evento.PruebaDeVidaSuperada);
                    cmd.Parameters.AddWithValue("@IndiceVida", evento.IndiceVida);
                    cmd.Parameters.AddWithValue("@DetallePruebaVida", (object)evento.DetallePruebaVida ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DistanciaChi2", (object)evento.DistanciaChi2 ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ConfianzaBiometrica", (object)evento.ConfianzaBiometrica ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NivelSeguridad", (object)evento.NivelSeguridad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RostrosDetectados", evento.RostrosDetectados > 0 ? evento.RostrosDetectados : 1);
                    cmd.Parameters.AddWithValue("@AdvertenciaMultiplesRostros", evento.AdvertenciaMultiplesRostros);
                    cmd.Parameters.AddWithValue("@RutaEvidenciaFoto", (object)evento.RutaEvidenciaFoto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IpTerminal", (object)evento.IpTerminal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Observaciones", (object)evento.Observaciones ?? DBNull.Value);

                    object idGenerado = cmd.ExecuteScalar();
                    return idGenerado != null ? Convert.ToInt32(idGenerado) : 0;
                }
            }
        }

        /// <summary>
        /// Consulta los registros de auditoría biométrica con filtros militares por fecha, resultado y documento.
        /// </summary>
        public List<AuditoriaBiometrica> ConsultarAuditorias(DateTime? fechaInicio, DateTime? fechaFin, string resultadoFiltro, string documentoFiltro, int limite = 100)
        {
            List<AuditoriaBiometrica> lista = new List<AuditoriaBiometrica>();

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string sql = @"
                    SELECT TOP (@limite)
                        ab.Id,
                        ab.Fecha,
                        ab.IdUsuarioOperador,
                        ISNULL(u.Nombre, 'Operador Sistema') AS NombreOperador,
                        ab.DocumentoEvaluado,
                        ab.IdPersonal,
                        ISNULL(p.Nombres + ' ' + p.Apellidos, 'Sujeto No Censado') AS NombrePersonal,
                        ISNULL(r.Nombre, 'N/A') + ' - ' + ISNULL(un.Nombre, 'N/A') AS GradoUnidadPersonal,
                        ab.MetodoValidacion,
                        ab.ResultadoValidacion,
                        ab.PruebaDeVidaSuperada,
                        ab.IndiceVida,
                        ab.DetallePruebaVida,
                        ab.DistanciaChi2,
                        ab.ConfianzaBiometrica,
                        ab.NivelSeguridad,
                        ab.RostrosDetectados,
                        ab.AdvertenciaMultiplesRostros,
                        ab.RutaEvidenciaFoto,
                        ab.IpTerminal,
                        ab.Observaciones
                    FROM dbo.AuditoriaBiometrica ab
                    LEFT JOIN dbo.Usuario u ON ab.IdUsuarioOperador = u.Id
                    LEFT JOIN dbo.Personal p ON ab.IdPersonal = p.Id
                    LEFT JOIN dbo.Rango r ON p.IdRango = r.Id
                    LEFT JOIN dbo.Unidad un ON p.IdUnidad = un.Id
                    WHERE 1 = 1 ";

                if (fechaInicio.HasValue)
                {
                    sql += " AND ab.Fecha >= @fechaInicio ";
                }
                if (fechaFin.HasValue)
                {
                    sql += " AND ab.Fecha <= @fechaFin ";
                }
                if (!string.IsNullOrWhiteSpace(resultadoFiltro) && resultadoFiltro != "TODOS")
                {
                    sql += " AND ab.ResultadoValidacion = @resultadoFiltro ";
                }
                if (!string.IsNullOrWhiteSpace(documentoFiltro))
                {
                    sql += " AND ab.DocumentoEvaluado LIKE @docFiltro ";
                }

                sql += " ORDER BY ab.Fecha DESC ";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@limite", limite > 0 ? limite : 100);

                    if (fechaInicio.HasValue)
                        cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio.Value);
                    if (fechaFin.HasValue)
                        cmd.Parameters.AddWithValue("@fechaFin", fechaFin.Value);
                    if (!string.IsNullOrWhiteSpace(resultadoFiltro) && resultadoFiltro != "TODOS")
                        cmd.Parameters.AddWithValue("@resultadoFiltro", resultadoFiltro.Trim());
                    if (!string.IsNullOrWhiteSpace(documentoFiltro))
                        cmd.Parameters.AddWithValue("@docFiltro", "%" + documentoFiltro.Trim() + "%");

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var a = new AuditoriaBiometrica
                            {
                                Id = dr.GetInt32(dr.GetOrdinal("Id")),
                                Fecha = dr.GetDateTime(dr.GetOrdinal("Fecha")),
                                IdUsuarioOperador = dr.GetInt32(dr.GetOrdinal("IdUsuarioOperador")),
                                NombreOperador = dr["NombreOperador"].ToString(),
                                DocumentoEvaluado = dr["DocumentoEvaluado"] != DBNull.Value ? dr["DocumentoEvaluado"].ToString() : null,
                                IdPersonal = dr["IdPersonal"] != DBNull.Value ? (int?)dr.GetInt32(dr.GetOrdinal("IdPersonal")) : null,
                                NombrePersonal = dr["NombrePersonal"].ToString(),
                                GradoUnidadPersonal = dr["GradoUnidadPersonal"].ToString(),
                                MetodoValidacion = dr["MetodoValidacion"].ToString(),
                                ResultadoValidacion = dr["ResultadoValidacion"].ToString(),
                                PruebaDeVidaSuperada = dr.GetBoolean(dr.GetOrdinal("PruebaDeVidaSuperada")),
                                IndiceVida = Convert.ToDouble(dr["IndiceVida"]),
                                DetallePruebaVida = dr["DetallePruebaVida"] != DBNull.Value ? dr["DetallePruebaVida"].ToString() : null,
                                DistanciaChi2 = dr["DistanciaChi2"] != DBNull.Value ? (double?)Convert.ToDouble(dr["DistanciaChi2"]) : null,
                                ConfianzaBiometrica = dr["ConfianzaBiometrica"] != DBNull.Value ? (double?)Convert.ToDouble(dr["ConfianzaBiometrica"]) : null,
                                NivelSeguridad = dr["NivelSeguridad"] != DBNull.Value ? dr["NivelSeguridad"].ToString() : null,
                                RostrosDetectados = dr.GetInt32(dr.GetOrdinal("RostrosDetectados")),
                                AdvertenciaMultiplesRostros = dr.GetBoolean(dr.GetOrdinal("AdvertenciaMultiplesRostros")),
                                RutaEvidenciaFoto = dr["RutaEvidenciaFoto"] != DBNull.Value ? dr["RutaEvidenciaFoto"].ToString() : null,
                                IpTerminal = dr["IpTerminal"] != DBNull.Value ? dr["IpTerminal"].ToString() : null,
                                Observaciones = dr["Observaciones"] != DBNull.Value ? dr["Observaciones"].ToString() : null
                            };
                            lista.Add(a);
                        }
                    }
                }
            }

            return lista;
        }

        /// <summary>
        /// Obtiene un resumen táctico de alertas e incidentes de seguridad biométrica (últimas 24 horas o período).
        /// </summary>
        public (int totalEscaneos, int exitosos, int spoofingBloqueados, int denegados, int alertasMultiples) ObtenerEstadisticas(DateTime? desde = null)
        {
            DateTime fechaDesde = desde ?? DateTime.Today;

            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string sql = @"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN ResultadoValidacion = 'EXITOSO' THEN 1 ELSE 0 END) AS Exitosos,
                        SUM(CASE WHEN ResultadoValidacion = 'SPOOFING_RECHAZADO' THEN 1 ELSE 0 END) AS Spoofing,
                        SUM(CASE WHEN ResultadoValidacion IN ('NO_COINCIDE', 'CALIDAD_INSUFICIENTE') THEN 1 ELSE 0 END) AS Denegados,
                        SUM(CASE WHEN AdvertenciaMultiplesRostros = 1 THEN 1 ELSE 0 END) AS Multiples
                    FROM dbo.AuditoriaBiometrica
                    WHERE Fecha >= @desde";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@desde", fechaDesde);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return (
                                dr["Total"] != DBNull.Value ? Convert.ToInt32(dr["Total"]) : 0,
                                dr["Exitosos"] != DBNull.Value ? Convert.ToInt32(dr["Exitosos"]) : 0,
                                dr["Spoofing"] != DBNull.Value ? Convert.ToInt32(dr["Spoofing"]) : 0,
                                dr["Denegados"] != DBNull.Value ? Convert.ToInt32(dr["Denegados"]) : 0,
                                dr["Multiples"] != DBNull.Value ? Convert.ToInt32(dr["Multiples"]) : 0
                            );
                        }
                    }
                }
            }

            return (0, 0, 0, 0, 0);
        }
    }
}
