using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;

namespace ProyectoIndividual.Vista
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        private RegistroSesionesD RSD = new RegistroSesionesD();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.Form != null)
                {
                    Page.Form.Enctype = "multipart/form-data";
                }

                if (!IsPostBack)
                {
                    CargarUsuarioActual();
                    VerificarSesionActiva();
                    ConfigurarMenuSegunRol();
                }
                else
                {
                    ConfigurarMenuSegunRol();
                }
            }
            catch (Exception)
            {
                Response.Redirect("~/Vista/Statics/Error.aspx");
            }
        }

        private void ConfigurarMenuSegunRol()
        {
            string rol = Session["Rol"]?.ToString()?.ToLower() ?? "";
            bool esAdmin = (rol == "super administrador" || rol == "superadministrador" || rol == "administrador");

            if (liAdminUsuarios != null)
            {
                liAdminUsuarios.Visible = esAdmin;
            }

            if (liRegistrarUsuario != null)
            {
                liRegistrarUsuario.Visible = esAdmin;
            }

            if (dividerAdmin != null)
            {
                dividerAdmin.Visible = esAdmin;
            }
        }

        private void CargarUsuarioActual()
        {
            if (Session["Nombre"] != null)
            {
                lblUsuario.Text = Session["Nombre"].ToString();
            }
            else
            {
                lblUsuario.Text = "Usuario no identificado";
                Response.Redirect("~/Vista/Auth/Login.aspx");
            }
        }

        private void VerificarSesionActiva()
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Vista/Auth/Login.aspx");
            }
        }
        protected void lbCerrar_Click(object sender, EventArgs e)
        {
            try
            {
                string email = Session["Email"]?.ToString() ?? Session["Usuario"]?.ToString();

                if (!string.IsNullOrEmpty(email))
                {
                    RSD.RegistrarCierreSesion(email);
                }

                Session.Clear();
                Session.Abandon();
                Session.RemoveAll();

                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
                }

                Response.Redirect("~/Vista/Auth/Login.aspx");
            }
            catch (Exception)
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("~/Vista/Auth/Login.aspx");
            }
        }
        protected void Page_PreRender(object sender, EventArgs e)
        {
            string nombre = Session["Nombre"]?.ToString() ?? Session["NombreUsuario"]?.ToString();
            if (!string.IsNullOrEmpty(nombre) && lblUsuario.Text != nombre)
            {
                lblUsuario.Text = nombre;
            }
        }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["Usuario"] != null)
            {
                var usuario = Session["Usuario"];
                if (usuario != null)
                {
                    int intentos = 1;
                    Session["IntentosFallidos"] = intentos;
                }
            }
        }
    }
}