using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace ProyectoIndividual.Logica
{
    public class UsuariosL
    {
        private readonly UsuariosD datos = new UsuariosD();
        private readonly RegistroSesionesD sesionesD = new RegistroSesionesD();

        public List<Usuario> ListarUsuarios(string filtro = null, int? idRol = null, bool? soloActivos = null)
        {
            return datos.MtListarUsuarios(filtro, idRol, soloActivos);
        }

        public Usuario ObtenerPorId(int id)
        {
            if (id <= 0) return null;
            return datos.MtObtenerUsuarioPorId(id);
        }

        public List<TipoRol> ListarRoles()
        {
            return datos.MtListarRoles();
        }

        public (bool ok, string mensaje) RegistrarUsuario(Usuario usuario, string clavePlana, int idUsuarioAuditor, string ipEquipo)
        {
            if (usuario == null)
                return (false, "Los datos del usuario son obligatorios.");

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                return (false, "El nombre completo es obligatorio.");

            if (usuario.Nombre.Trim().Length < 3)
                return (false, "El nombre debe tener al menos 3 caracteres.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                return (false, "El correo electrónico es obligatorio.");

            if (!EsEmailValido(usuario.Email))
                return (false, "El formato del correo electrónico no es válido.");

            if (usuario.IdRol <= 0 && usuario.Rol != null && usuario.Rol.Id > 0)
                usuario.IdRol = usuario.Rol.Id;

            if (usuario.IdRol <= 0)
                return (false, "Debe seleccionar un rol para el usuario.");

            if (string.IsNullOrWhiteSpace(clavePlana))
                return (false, "La contraseña inicial es obligatoria.");

            if (clavePlana.Length < 6)
                return (false, "La contraseña debe tener al menos 6 caracteres.");

            if (datos.MtExisteEmail(usuario.Email))
                return (false, $"El correo '{usuario.Email.Trim().ToLower()}' ya se encuentra registrado en el sistema.");

            // Encriptación segura PBKDF2
            usuario.Contraseña = SeguridadClave.HashPassword(clavePlana);

            var resultado = datos.MtInsertarUsuario(usuario);

            if (resultado.ok && idUsuarioAuditor > 0)
            {
                sesionesD.RegistrarEventoAuditoria(
                    idUsuarioAuditor,
                    "GESTION_USUARIOS",
                    "REGISTRO_USUARIO",
                    $"Registro de usuario: {usuario.Email.ToLower()} ({usuario.Nombre}) con IdRol={usuario.IdRol}",
                    resultado.nuevoId,
                    ipEquipo
                );
            }

            return (resultado.ok, resultado.mensaje);
        }

        public (bool ok, string mensaje) ActualizarUsuario(Usuario usuario, string nuevaClaveOpcional, int idUsuarioAuditor, string ipEquipo)
        {
            if (usuario == null || usuario.Id <= 0)
                return (false, "Identificador de usuario no válido.");

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                return (false, "El nombre completo es obligatorio.");

            if (usuario.Nombre.Trim().Length < 3)
                return (false, "El nombre debe tener al menos 3 caracteres.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                return (false, "El correo electrónico es obligatorio.");

            if (!EsEmailValido(usuario.Email))
                return (false, "El formato del correo electrónico no es válido.");

            if (usuario.IdRol <= 0 && usuario.Rol != null && usuario.Rol.Id > 0)
                usuario.IdRol = usuario.Rol.Id;

            if (usuario.IdRol <= 0)
                return (false, "Debe seleccionar un rol para el usuario.");

            if (datos.MtExisteEmail(usuario.Email, usuario.Id))
                return (false, $"El correo '{usuario.Email.Trim().ToLower()}' ya está en uso por otro usuario.");

            Usuario usuarioExistente = datos.MtObtenerUsuarioPorId(usuario.Id);
            if (usuarioExistente == null)
                return (false, "El usuario a actualizar no existe.");

            // Salvaguardas de seguridad en cambio de estado a inactivo
            if (!usuario.Activo && usuarioExistente.Activo)
            {
                if (usuario.Id == idUsuarioAuditor)
                    return (false, "No puedes desactivar tu propia cuenta mientras estás en sesión.");

                if (EsSuperAdmin(usuarioExistente.Rol?.Nombre) && datos.MtContarSuperAdministradoresActivos() <= 1)
                    return (false, "Acción denegada: no es posible desactivar al único Super Administrador activo.");
            }

            bool actualizarClave = false;
            if (!string.IsNullOrWhiteSpace(nuevaClaveOpcional))
            {
                if (nuevaClaveOpcional.Length < 6)
                    return (false, "La nueva contraseña debe tener al menos 6 caracteres.");

                usuario.Contraseña = SeguridadClave.HashPassword(nuevaClaveOpcional);
                actualizarClave = true;
            }

            var resultado = datos.MtActualizarUsuario(usuario, actualizarClave);

            if (resultado.ok && idUsuarioAuditor > 0)
            {
                string desc = $"Actualización de usuario Id={usuario.Id} ({usuario.Email})";
                if (actualizarClave) desc += " con cambio de contraseña";

                sesionesD.RegistrarEventoAuditoria(
                    idUsuarioAuditor,
                    "GESTION_USUARIOS",
                    "EDICION_USUARIO",
                    desc,
                    usuario.Id,
                    ipEquipo
                );
            }

            return resultado;
        }

        public (bool ok, string mensaje) CambiarEstadoUsuario(int idUsuarioObjetivo, bool nuevoEstado, int idUsuarioAuditor, string ipEquipo)
        {
            if (idUsuarioObjetivo <= 0)
                return (false, "Identificador de usuario no válido.");

            if (!nuevoEstado && idUsuarioObjetivo == idUsuarioAuditor)
                return (false, "No puedes desactivar tu propia cuenta mientras estás en sesión.");

            Usuario usuario = datos.MtObtenerUsuarioPorId(idUsuarioObjetivo);
            if (usuario == null)
                return (false, "El usuario seleccionado no existe.");

            if (!nuevoEstado && EsSuperAdmin(usuario.Rol?.Nombre) && datos.MtContarSuperAdministradoresActivos() <= 1)
            {
                return (false, "Acción denegada: no es posible desactivar al único Super Administrador activo.");
            }

            var resultado = datos.MtCambiarEstadoUsuario(idUsuarioObjetivo, nuevoEstado);

            if (resultado.ok && idUsuarioAuditor > 0)
            {
                string accion = nuevoEstado ? "REACTIVACION_USUARIO" : "DESACTIVACION_USUARIO";
                string detalle = nuevoEstado ? "Reactivación de acceso para usuario" : "Desactivación de acceso y cierre de sesión para usuario";

                sesionesD.RegistrarEventoAuditoria(
                    idUsuarioAuditor,
                    "GESTION_USUARIOS",
                    accion,
                    $"{detalle}: {usuario.Email} ({usuario.Nombre})",
                    idUsuarioObjetivo,
                    ipEquipo
                );
            }

            return resultado;
        }

        public List<UsuarioActividadDTO> ObtenerActividadUsuarios(
            string filtroUsuario = null,
            int? idRol = null,
            string estadoSesion = null,
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null)
        {
            return datos.MtObtenerActividadUsuarios(filtroUsuario, idRol, estadoSesion, fechaInicio, fechaFin);
        }

        public (int totalRegistrados, int totalActivos, int enLinea, int sesionesHoy) ObtenerMetricasResumen()
        {
            return datos.MtObtenerMetricasResumen();
        }

        private bool EsEmailValido(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email)) return false;
                var addr = new MailAddress(email.Trim());
                return addr.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private bool EsSuperAdmin(string rolNombre)
        {
            if (string.IsNullOrWhiteSpace(rolNombre)) return false;
            string lower = rolNombre.ToLower();
            return lower.Contains("super administrador") || lower.Contains("superadministrador");
        }
    }
}
