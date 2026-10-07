using ProyectoIndividual.Datos;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Administracion
{
    public partial class RegistrarUsuario : System.Web.UI.Page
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

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string email = txtEmail.Text.Trim();
                string clave = txtClave.Text.Trim();
                string confirmarClave = txtConfirmarClave.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MostrarAlerta("warning", "Campo Requerido", "Por favor ingrese el nombre completo del usuario.");
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    MostrarAlerta("warning", "Campo Requerido", "Por favor ingrese el correo institucional.");
                    txtEmail.Focus();
                    return;
                }

                if (!int.TryParse(ddlRol.SelectedValue, out int idRol) || idRol <= 0)
                {
                    MostrarAlerta("warning", "Campo Requerido", "Debe seleccionar un rol para el usuario.");
                    ddlRol.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(clave))
                {
                    MostrarAlerta("warning", "Campo Requerido", "La contraseña inicial es obligatoria.");
                    txtClave.Focus();
                    return;
                }

                if (clave.Length < 6)
                {
                    MostrarAlerta("warning", "Contraseña Insegura", "La contraseña debe contener al menos 6 caracteres.");
                    txtClave.Focus();
                    return;
                }

                if (clave != confirmarClave)
                {
                    MostrarAlerta("warning", "Verificación Fallida", "Las contraseñas ingresadas no coinciden.");
                    txtConfirmarClave.Focus();
                    return;
                }

                Usuario nuevo = new Usuario
                {
                    Nombre = nombre,
                    Email = email,
                    IdRol = idRol,
                    Activo = chkActivo.Checked
                };

                var res = usuariosL.RegistrarUsuario(nuevo, clave, IdUsuarioAuditor, IpEquipo);

                if (res.ok)
                {
                    MostrarAlertaExitoConRedireccion("¡Usuario Creado Exitosamente!", res.mensaje, "~/Vista/Administracion/GestionUsuarios.aspx");
                }
                else
                {
                    MostrarAlerta("error", "No se pudo registrar", res.mensaje);
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error Inesperado", "Ocurrió un error al procesar el registro: " + ex.Message);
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

        private void MostrarAlertaExitoConRedireccion(string titulo, string mensaje, string urlDestino)
        {
            string safeTitle = HttpUtility.JavaScriptStringEncode(titulo ?? "Operación Exitosa");
            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje ?? "");
            string resolvedUrl = ResolveUrl(urlDestino ?? "~/Vista/Administracion/GestionUsuarios.aspx");
            string safeUrl = HttpUtility.JavaScriptStringEncode(resolvedUrl);
            string reloadUrl = HttpUtility.JavaScriptStringEncode(ResolveUrl("~/Vista/Administracion/RegistrarUsuario.aspx"));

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
                    cancelButtonText: '<i class=""bi bi-plus""></i> Registrar Otro',
                    cancelButtonColor: '#334155'
                }}).then((result) => {{
                    if (result.isConfirmed) {{
                        window.location.href = '{safeUrl}';
                    }} else {{
                        window.location.href = '{reloadUrl}';
                    }}
                }});
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }
    }
}
