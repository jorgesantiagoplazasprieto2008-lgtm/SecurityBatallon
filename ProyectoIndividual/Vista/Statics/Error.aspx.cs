using System;
using System.Web;
using System.Web.UI;

namespace ProyectoIndividual.Vista.Statics
{
    public partial class Error : System.Web.UI.Page
    {
        public int SegundosRedireccion { get; set; } = 5;
        public string UrlRedireccion { get; set; } = "../Auth/Login.aspx";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ConfigurarPaginaError();
            }
        }

        private void ConfigurarPaginaError()
        {
            // Leer mensaje personalizado por QueryString o Session
            string mensaje = Request.QueryString["msg"];
            string titulo = Request.QueryString["titulo"];
            string target = Request.QueryString["redirect"];
            string timeStr = Request.QueryString["time"];

            if (Session["ErrorMessage"] != null)
            {
                mensaje = Session["ErrorMessage"].ToString();
                Session.Remove("ErrorMessage");
            }

            if (!string.IsNullOrWhiteSpace(mensaje))
            {
                lblMensajeError.Text = HttpUtility.HtmlEncode(mensaje);
            }

            if (!string.IsNullOrWhiteSpace(titulo))
            {
                lblTituloError.Text = HttpUtility.HtmlEncode(titulo);
            }

            if (!string.IsNullOrWhiteSpace(target))
            {
                UrlRedireccion = target;
            }
            else
            {
                // Si la sesión no existe, redirigir a Login.aspx, de lo contrario a la vista previa o principal
                if (Session["Usuario"] == null)
                {
                    UrlRedireccion = "~/Vista/Auth/Login.aspx";
                }
                else
                {
                    UrlRedireccion = "~/Vista/Monitoreo/ControlAcceso.aspx";
                }
            }

            try
            {
                UrlRedireccion = ResolveUrl(UrlRedireccion);
            }
            catch
            {
                UrlRedireccion = "/Vista/Auth/Login.aspx";
            }

            btnRedirigirYa.HRef = UrlRedireccion;

            int parsedTime;
            if (int.TryParse(timeStr, out parsedTime) && parsedTime > 0)
            {
                SegundosRedireccion = parsedTime;
            }
        }
    }
}