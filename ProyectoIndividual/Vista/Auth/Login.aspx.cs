using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Web;
using System.Web.UI;

namespace ProyectoIndividual.Vista.Auth
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly LoginL logica = new LoginL();
        private readonly RegistroSesionesL sesionesLogica = new RegistroSesionesL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null)
                Response.Redirect("~/Vista/Monitoreo/ControlAcceso.aspx");
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text.Trim();
                string clave = txtClave.Text.Trim();

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(clave))
                {
                    MostrarSwal("Campos incompletos", "Por favor, ingrese su correo y contraseña.", "warning");
                    return;
                }

                Usuario oDatosU = new Usuario()
                {
                    Email = email,
                    Contraseña = clave
                };

                Usuario user = logica.ValidarLogin(oDatosU);

                if (user != null)
                {
                    // Guardar datos en sesión
                    Session["Nombre"] = user.Nombre;
                    Session["NombreUsuario"] = user.Nombre;
                    Session["Email"] = user.Email;
                    Session["Usuario"] = user.Email;
                    Session["Rol"] = user.Rol?.Nombre ?? "Usuario";
                    Session["IdUsuario"] = user.Id;

                    // ==== CORRECCIÓN: Manejar UltimoAcceso de forma segura ====
                    string ultimoAcceso = "Primera vez";

                    // Verificar si UltimoAcceso tiene valor antes de usarlo
                    if (user.UltimoAcceso.HasValue)
                    {
                        ultimoAcceso = user.UltimoAcceso.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    }

                    string nombreUsuario = HttpUtility.JavaScriptStringEncode(user.Nombre ?? "Usuario");
                    string rolUsuario = HttpUtility.JavaScriptStringEncode(user.Rol?.Nombre ?? "Usuario");

                    // Registrar inicio de sesión y auditoría
                    logica.RegistrarInicioSesion(email);
                    sesionesLogica.IniciarSesion(email, Request.UserHostAddress);

                    // Mostrar SweetAlert de bienvenida
                    string safeNombre = HttpUtility.JavaScriptStringEncode(nombreUsuario);
                    string safeRol = HttpUtility.JavaScriptStringEncode(rolUsuario);
                    string safeUltimoAcceso = HttpUtility.JavaScriptStringEncode(ultimoAcceso);
                    string htmlNombre = HttpUtility.HtmlEncode(nombreUsuario);
                    string htmlRol = HttpUtility.HtmlEncode(rolUsuario);
                    string htmlUltimoAcceso = HttpUtility.HtmlEncode(ultimoAcceso);

                    string urlGuardia = HttpUtility.JavaScriptStringEncode(ResolveUrl("~/Vista/Monitoreo/ControlAcceso.aspx"));
                    string urlAdmin = HttpUtility.JavaScriptStringEncode(ResolveUrl("~/Vista/Monitoreo/ReportesDeIngreso.aspx"));

                    string script = $@"
                        Swal.fire({{
                            icon: 'success',
                            title: '¡Bienvenido/a {safeNombre}!',
                            html: `
                                <div style='text-align: left;'>
                                    <p>✅ Has ingresado correctamente al Sistema Batallón</p>
                                    <p>📅 Último acceso: {htmlUltimoAcceso}</p>
                                    <p>🕐 Hora actual: {DateTime.Now:HH:mm:ss}</p>
                                    <hr style='border-color: rgba(255,255,255,0.1);'>
                                    <small style='color: rgba(255,255,255,0.5);'>Rol: {htmlRol}</small>
                                </div>
                            `,
                            timer: 5000,
                            timerProgressBar: true,
                            showConfirmButton: true,
                            confirmButtonColor: '#00ffc8',
                            confirmButtonText: 'Continuar',
                            background: '#0a0e17',
                            color: '#ffffff',
                            width: 450,
                            allowOutsideClick: false
                        }}).then((result) => {{
                            if (result.isConfirmed || result.dismiss === 'timer') {{
                                var rol = '{safeRol}'.toLowerCase();
                                if (rol === 'guardia') {{
                                    window.location.href = '{urlGuardia}';
                                }} else {{
                                    window.location.href = '{urlAdmin}';
                                }}
                            }}
                        }});
                    ";

                    ScriptManager.RegisterStartupScript(this, GetType(), "Bienvenida", script, true);
                }
                else
                {
                    // Credenciales incorrectas
                    string script = @"
                        Swal.fire({
                            icon: 'error',
                            title: 'Acceso Denegado',
                            text: 'Credenciales incorrectas. Por favor, verifique su correo y contraseña.',
                            confirmButtonColor: '#ff6b6b',
                            confirmButtonText: 'Intentar nuevamente',
                            background: '#0a0e17',
                            color: '#ffffff',
                            allowOutsideClick: false
                        }).then((result) => {
                            if (result.isConfirmed) {
                                document.getElementById('txtClave').value = '';
                                document.getElementById('txtEmail').focus();
                            }
                        });
                    ";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Error", script, true);

                    // Limpiar campos
                    txtClave.Text = "";
                    txtEmail.Focus();
                }
            }
            catch (Exception ex)
            {
                string script = $@"
                    Swal.fire({{
                        icon: 'error',
                        title: 'Error',
                        text: 'Ocurrió un error al iniciar sesión: {HttpUtility.JavaScriptStringEncode(ex.Message)}',
                        confirmButtonColor: '#ff6b6b',
                        confirmButtonText: 'Aceptar',
                        background: '#0a0e17',
                        color: '#ffffff'
                    }});
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "ErrorExcepcion", script, true);
            }
        }

        private void MostrarSwal(string titulo, string mensaje, string tipo)
        {
            string script = $@"
                Swal.fire({{
                    icon: '{HttpUtility.JavaScriptStringEncode(tipo ?? "info")}',
                    title: '{HttpUtility.JavaScriptStringEncode(titulo ?? "")}',
                    text: '{HttpUtility.JavaScriptStringEncode(mensaje ?? "")}',
                    confirmButtonColor: '{(tipo == "warning" ? "#d4af37" : "#00ffc8")}',
                    confirmButtonText: 'Aceptar',
                    background: '#0a0e17',
                    color: '#ffffff'
                }});
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "Swal", script, true);
        }
    }
}