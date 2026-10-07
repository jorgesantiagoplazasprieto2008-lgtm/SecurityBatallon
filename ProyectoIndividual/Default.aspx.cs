using System;
using System.Web.UI;

namespace ProyectoIndividual
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null)
            {
                Response.Redirect("~/Vista/Monitoreo/ControlAcceso.aspx");
            }
            else
            {
                Response.Redirect("~/Vista/Auth/Login.aspx");
            }
        }
    }
}
