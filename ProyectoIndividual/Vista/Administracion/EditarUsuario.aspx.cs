using ProyectoIndividual.Datos;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Administracion
{
    public partial class EditarUsuario : System.Web.UI.Page
    {
        private readonly UsuariosL usuariosL = new UsuariosL();
        private readonly RegistroSesionesD sesionesD = new RegistroSesionesD();

        private int IdUsuarioAuditor
        {
            get
            {
                if (Session["IdUsuario"] != null && int.TryParse(Session["IdUsuario"].ToString(), out int idSesion))
                    return idSesion;

                string email = Session["Email"]?.ToString() ?? Session["Usuario"]?.ToString();
                if (!string.IsNullOrEmpty(email))
                {
                    int idDb = sesionesD.ObtenerIdUsuarioPorEmail(email);
                    if (idDb > 0)
                    {
                        Session["IdUsuario"] = idDb;
                        return idDb;
                    }
                }

                return 0;
            }
        }

        private string IpEquipo => Request.UserHostAddress ?? "127.0.0.1";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificación estricta de autenticación y rol RBAC
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Vista/Auth/Login.aspx");
                return;
            }

            string rol = Session["Rol"]?.ToString()?.ToLower() ?? "";
            if (rol != "super administrador" && rol != "superadministrador" && rol != "administrador")
            {
                // Usuario sin privilegios administrativos (ej: Guardia)
                Response.Redirect("~/Vista/Monitoreo/ControlAcceso.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarRoles();

                if (Request.QueryString["id"] != null && int.TryParse(Request.QueryString["id"], out int idUsuario))
                {
                    CargarDatosUsuario(idUsuario);
                }
                else
                {
                    Response.Redirect("~/Vista/Administracion/GestionUsuarios.aspx");
                }
            }
        }

        private void CargarRoles()
        {
            try
            {
                var roles = usuariosL.ListarRoles();
                ddlRol.DataSource = roles;
                ddlRol.DataTextField = "Nombre";
                ddlRol.DataValueField = "Id";
                ddlRol.DataBind();
                ddlRol.Items.Insert(0, new ListItem("-- Seleccione Rol --", "0"));
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "No se pudieron cargar los roles: " + ex.Message);
            }
        }

        private void CargarDatosUsuario(int idUsuario)
        {
            try
            {
                Usuario u = usuariosL.ObtenerPorId(idUsuario);
                if (u == null)
                {
                    MostrarAlertaConRedireccion("error", "Usuario no encontrado", "El usuario solicitado no existe en la base de datos.", "GestionUsuarios.aspx");
                    return;
                }

                hfIdUsuario.Value = u.Id.ToString();
                txtNombre.Text = u.Nombre;
                txtEmail.Text = u.Email;
                ddlRol.SelectedValue = u.IdRol.ToString();
                chkActivo.Checked = u.Activo;

                // Información visual en el encabezado
                litAvatarInicial.Text = string.IsNullOrWhiteSpace(u.Nombre) ? "U" : u.Nombre.Trim().Substring(0, 1).ToUpper();
                litNombreHeader.Text = HttpUtility.HtmlEncode(u.Nombre);
                litIdDisplay.Text = u.Id.ToString();
                litEmailDisplay.Text = HttpUtility.HtmlEncode(u.Email);

                string nombreRol = u.Rol?.Nombre ?? "Sin Rol";
                litRolTexto.Text = HttpUtility.HtmlEncode(nombreRol);
                badgeRolSpan.Attributes["class"] = nombreRol.ToLower().Contains("admin") 
                    ? "badge-military badge-role-admin" 
                    : "badge-military badge-role-guard";

                if (u.Activo)
                {
                    litEstadoTexto.Text = "Activo";
                    badgeEstadoSpan.Attributes["class"] = "badge-military badge-active";
                    iconEstadoI.Attributes["class"] = "bi bi-check-circle-fill";
                    btnReactivarDirecto.Visible = false;
                }
                else
                {
                    litEstadoTexto.Text = "Desactivado";
                    badgeEstadoSpan.Attributes["class"] = "badge-military badge-inactive";
                    iconEstadoI.Attributes["class"] = "bi bi-x-circle-fill";
                    btnReactivarDirecto.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error al cargar usuario", ex.Message);
            }
        }

        protected void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(hfIdUsuario.Value, out int idUsuario) || idUsuario <= 0)
                {
                    MostrarAlerta("error", "Identificador Inválido", "No se identificó el usuario a modificar.");
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                string email = txtEmail.Text.Trim();
                string nuevaClave = txtNuevaClave.Text.Trim();
                string confirmarClave = txtConfirmarClave.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MostrarAlerta("warning", "Campo Requerido", "El nombre completo es obligatorio.");
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    MostrarAlerta("warning", "Campo Requerido", "El correo institucional es obligatorio.");
                    txtEmail.Focus();
                    return;
                }

                if (!int.TryParse(ddlRol.SelectedValue, out int idRol) || idRol <= 0)
                {
                    MostrarAlerta("warning", "Campo Requerido", "Debe seleccionar un rol militar.");
                    ddlRol.Focus();
                    return;
                }

                // Validación de cambio opcional de contraseña
                if (!string.IsNullOrWhiteSpace(nuevaClave))
                {
                    if (nuevaClave.Length < 6)
                    {
                        MostrarAlerta("warning", "Contraseña Insegura", "La nueva contraseña debe tener al menos 6 caracteres.");
                        txtNuevaClave.Focus();
                        return;
                    }

                    if (nuevaClave != confirmarClave)
                    {
                        MostrarAlerta("warning", "Discrepancia", "Las nuevas contraseñas ingresadas no coinciden.");
                        txtConfirmarClave.Focus();
                        return;
                    }
                }

                Usuario modificado = new Usuario
                {
                    Id = idUsuario,
                    Nombre = nombre,
                    Email = email,
                    IdRol = idRol,
                    Activo = chkActivo.Checked
                };

                var res = usuariosL.ActualizarUsuario(modificado, nuevaClave, IdUsuarioAuditor, IpEquipo);

                if (res.ok)
                {
                    // Limpiar campos de contraseña
                    txtNuevaClave.Text = "";
                    txtConfirmarClave.Text = "";

                    // Recargar datos actualizados
                    CargarDatosUsuario(idUsuario);

                    MostrarAlertaExitoConOpciones("¡Actualización Exitosa!", res.mensaje, "GestionUsuarios.aspx");
                }
                else
                {
                    MostrarAlerta("warning", "Atención", res.mensaje);
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error Inesperado", "Ocurrió un error al actualizar: " + ex.Message);
            }
        }

        protected void btnReactivarDirecto_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(hfIdUsuario.Value, out int idUsuario) || idUsuario <= 0)
                {
                    MostrarAlerta("error", "Identificador Inválido", "No se identificó el usuario.");
                    return;
                }

                var res = usuariosL.CambiarEstadoUsuario(idUsuario, true, IdUsuarioAuditor, IpEquipo);

                if (res.ok)
                {
                    CargarDatosUsuario(idUsuario);
                    MostrarAlerta("success", "¡Cuenta Reactivada!", "El usuario ha sido habilitado exitosamente y puede volver a ingresar al sistema.");
                }
                else
                {
                    MostrarAlerta("warning", "Atención", res.mensaje);
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al reactivar cuenta: " + ex.Message);
            }
        }

        private void MostrarAlerta(string icono, string titulo, string mensaje)
        {
            string safeIcon = HttpUtility.JavaScriptStringEncode(icono ?? "info");
            string safeTitle = HttpUtility.JavaScriptStringEncode(titulo ?? "");
            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje ?? "");

            string script = $@"
                Swal.fire({{
                    icon: '{safeIcon}',
                    title: '{safeTitle}',
                    text: '{safeMsg}',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonColor: '#00ffc8'
                }});
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

        private void MostrarAlertaConRedireccion(string icono, string titulo, string mensaje, string urlDestino)
        {
            string safeIcon = HttpUtility.JavaScriptStringEncode(icono ?? "info");
            string safeTitle = HttpUtility.JavaScriptStringEncode(titulo ?? "");
            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje ?? "");
            string resolvedUrl = ResolveUrl(urlDestino ?? "~/Vista/Administracion/GestionUsuarios.aspx");
            string safeUrl = HttpUtility.JavaScriptStringEncode(resolvedUrl);

            string script = $@"
                Swal.fire({{
                    icon: '{safeIcon}',
                    title: '{safeTitle}',
                    text: '{safeMsg}',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonColor: '#00ffc8'
                }}).then(() => {{
                    window.location.href = '{safeUrl}';
                }});
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

        private void MostrarAlertaExitoConOpciones(string titulo, string mensaje, string urlDestino)
        {
            string safeTitle = HttpUtility.JavaScriptStringEncode(titulo ?? "Operación Exitosa");
            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje ?? "");
            string resolvedUrl = ResolveUrl(urlDestino ?? "~/Vista/Administracion/GestionUsuarios.aspx");
            string safeUrl = HttpUtility.JavaScriptStringEncode(resolvedUrl);

            string script = $@"
                Swal.fire({{
                    icon: 'success',
                    title: '{safeTitle}',
                    text: '{safeMsg}',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonColor: '#00ffc8',
                    showCancelButton: true,
                    confirmButtonText: '<i class=""bi bi-arrow-left""></i> Ir al Directorio',
                    cancelButtonText: '<i class=""bi bi-check2""></i> Quedarse Aquí',
                    cancelButtonColor: '#334155'
                }}).then((result) => {{
                    if (result.isConfirmed) {{
                        window.location.href = '{safeUrl}';
                    }}
                }});
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }
    }
}
