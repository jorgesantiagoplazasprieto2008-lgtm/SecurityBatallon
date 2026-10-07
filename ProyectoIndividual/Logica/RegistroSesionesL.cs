using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ProyectoIndividual.Logica
{
    public class RegistroSesionesL
    {
        private RegistroSesionesD RSD = new RegistroSesionesD();

        public bool IniciarSesion(string email, string ipEquipo = null)
        {
            try
            {
                int idUsuario = RSD.ObtenerIdUsuarioPorEmail(email);

                if (idUsuario == 0)
                    return false;

                RSD.RegistrarInicioSesion(email, ipEquipo);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al iniciar sesión: " + ex.Message);
            }
        }

        public bool CerrarSesion(string email)
        {
            try
            {
                int idUsuario = RSD.ObtenerIdUsuarioPorEmail(email);

                if (idUsuario == 0)
                    return false;

                RSD.RegistrarCierreSesion(email);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cerrar sesión: " + ex.Message);
            }
        }

        public bool VerificarSesionActiva(string email)
        {
            try
            {
                return RSD.VerificarSesionActiva(email);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar sesión activa: " + ex.Message);
            }
        }

        public List<SesionUsuario> ObtenerHistorialSesiones(string email = null)
        {
            try
            {
                return RSD.ObtenerHistorialSesiones(email);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener historial de sesiones: " + ex.Message);
            }
        }

        public List<Auditoria> ObtenerAuditoria(int idUsuario = 0, string modulo = null)
        {
            try
            {
                return RSD.ObtenerAuditoria(idUsuario, modulo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener auditoría: " + ex.Message);
            }
        }

        public List<Usuario> ObtenerUsuariosActivos()
        {
            try
            {
                return RSD.ObtenerUsuariosActivos();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener usuarios activos: " + ex.Message);
            }
        }

        public SesionUsuario ObtenerSesionActivaUsuario(int idUsuario)
        {
            try
            {
                return RSD.ObtenerSesionActiva(idUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener sesión activa del usuario: " + ex.Message);
            }
        }

        public List<Auditoria> ObtenerAuditoriaPorFechas(DateTime fechaInicio, DateTime fechaFin, int idUsuario = 0)
        {
            try
            {
                return RSD.ObtenerAuditoriaPorFechas(fechaInicio, fechaFin, idUsuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener auditoría por fechas: " + ex.Message);
            }
        }

        public bool RegistrarEventoAuditoria(int idUsuario, string modulo, string accion, string descripcion = null, int? idRegistro = null, string ipEquipo = null)
        {
            try
            {
                if (idUsuario <= 0)
                    return false;

                return RSD.RegistrarEventoAuditoria(idUsuario, modulo, accion, descripcion, idRegistro, ipEquipo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar evento de auditoría: " + ex.Message);
            }
        }

        public int ObtenerIdUsuarioPorEmail(string email)
        {
            try
            {
                return RSD.ObtenerIdUsuarioPorEmail(email);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener ID de usuario: " + ex.Message);
            }
        }

        public bool EsUsuarioActivo(string email)
        {
            try
            {
                int idUsuario = RSD.ObtenerIdUsuarioPorEmail(email);
                return idUsuario > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar usuario activo: " + ex.Message);
            }
        }

        public Dictionary<string, object> ObtenerEstadisticasSesiones()
        {
            try
            {
                var estadisticas = new Dictionary<string, object>();

                List<SesionUsuario> sesiones = RSD.ObtenerHistorialSesiones(null);

                if (sesiones != null && sesiones.Count > 0)
                {
                    estadisticas.Add("TotalSesiones", sesiones.Count);
                    estadisticas.Add("SesionesActivas", sesiones.FindAll(s => s.FechaFin == null).Count);

                    var sesionesCerradas = sesiones.FindAll(s => s.FechaFin != null);
                    if (sesionesCerradas.Count > 0)
                    {
                        double promedioMinutos = 0;
                        foreach (var sesion in sesionesCerradas)
                        {
                            promedioMinutos += sesion.DuracionMinutos;
                        }
                        promedioMinutos = promedioMinutos / sesionesCerradas.Count;
                        estadisticas.Add("PromedioDuracionMinutos", Math.Round(promedioMinutos, 2));
                    }
                    else
                    {
                        estadisticas.Add("PromedioDuracionMinutos", 0);
                    }

                    var sesionesPorUsuario = new Dictionary<string, int>();
                    foreach (var sesion in sesiones)
                    {
                        if (sesionesPorUsuario.ContainsKey(sesion.Email))
                            sesionesPorUsuario[sesion.Email]++;
                        else
                            sesionesPorUsuario.Add(sesion.Email, 1);
                    }
                    estadisticas.Add("SesionesPorUsuario", sesionesPorUsuario);
                }
                else
                {
                    estadisticas.Add("TotalSesiones", 0);
                    estadisticas.Add("SesionesActivas", 0);
                    estadisticas.Add("PromedioDuracionMinutos", 0);
                    estadisticas.Add("SesionesPorUsuario", new Dictionary<string, int>());
                }

                return estadisticas;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener estadísticas de sesiones: " + ex.Message);
            }
        }

        public List<Auditoria> ObtenerAuditoriaPorModulo(string modulo)
        {
            try
            {
                return RSD.ObtenerAuditoria(0, modulo);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener auditoría por módulo: " + ex.Message);
            }
        }

        public List<Auditoria> ObtenerAuditoriaPorUsuario(string email)
        {
            try
            {
                int idUsuario = RSD.ObtenerIdUsuarioPorEmail(email);
                if (idUsuario == 0)
                    return new List<Auditoria>();

                return RSD.ObtenerAuditoria(idUsuario, null);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener auditoría por usuario: " + ex.Message);
            }
        }

        public bool FinalizarSesionesExpiradas()
        {
            try
            {
                List<SesionUsuario> sesionesActivas = ObtenerSesionesActivas();

                if (sesionesActivas == null || sesionesActivas.Count == 0)
                    return true;

                int contador = 0;
                foreach (var sesion in sesionesActivas)
                {
                    TimeSpan duracion = DateTime.Now - sesion.FechaInicio;
                    if (duracion.TotalHours > 8)
                    {
                        string email = sesion.Email;
                        if (!string.IsNullOrEmpty(email))
                        {
                            RSD.RegistrarCierreSesion(email);
                            contador++;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al finalizar sesiones expiradas: " + ex.Message);
            }
        }

        private List<SesionUsuario> ObtenerSesionesActivas()
        {
            try
            {
                List<SesionUsuario> todas = RSD.ObtenerHistorialSesiones(null);
                if (todas == null)
                    return new List<SesionUsuario>();

                return todas.FindAll(s => s.FechaFin == null);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener sesiones activas: " + ex.Message);
            }
        }
    }
}