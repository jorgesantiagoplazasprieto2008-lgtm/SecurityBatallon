using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Pages
{
    public partial class ListadoPersonal : System.Web.UI.Page
    {
        private ListarL LL = new ListarL();
        private EditarL EL = new EditarL();
        private List<Personal> listaPersonal = new List<Personal>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPersonal();
                ActualizarContador();
            }
        }

        private void CargarPersonal()
        {
            try
            {
                listaPersonal = LL.ListarPersonal();
                lvPersonal.DataSource = listaPersonal;
                lvPersonal.DataBind();
                ActualizarContador();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar personal: " + ex.Message);
            }
        }

        private void CargarPersonalFiltrado(string filtro)
        {
            try
            {
                if (string.IsNullOrEmpty(filtro))
                {
                    CargarPersonal();
                    return;
                }

                listaPersonal = LL.BuscarPersonal(filtro);
                lvPersonal.DataSource = listaPersonal;
                lvPersonal.DataBind();
                ActualizarContador();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al buscar personal: " + ex.Message);
            }
        }

        private void ActualizarContador()
        {
            try
            {
                if (lvPersonal.Items.Count > 0)
                {
                    lblTotalPersonal.Text = lvPersonal.Items.Count.ToString();
                }
                else
                {
                    lblTotalPersonal.Text = "0";
                }
            }
            catch
            {
                lblTotalPersonal.Text = "0";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            CargarPersonalFiltrado(filtro);
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarPersonal();
        }

        protected void lvPersonal_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int id))
                return;

            try
            {
                switch (e.CommandName)
                {
                    case "Editar":
                        Response.Redirect("~/Vista/DatosDePersonal/EditarPersonal.aspx?id=" + id);
                        break;

                    case "RemoverFoto":
                        var (okRem, msgRem) = EL.RemoverFotoPersonal(id);
                        if (okRem)
                        {
                            MostrarMensajeExito("Fotografía removida correctamente. Se restableció a la imagen predeterminada.");
                            CargarPersonal();
                        }
                        else
                        {
                            MostrarAlerta("error", "Error", msgRem);
                        }
                        break;

                    case "Desactivar":
                        EL.DesactivarPersonal(id);
                        MostrarMensajeExito("Personal desactivado correctamente");
                        CargarPersonal();
                        break;

                    case "Reactivar":
                        EL.ActivarPersonal(id);
                        MostrarMensajeExito("Personal reactivado correctamente");
                        CargarPersonal();
                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al procesar la solicitud: " + ex.Message);
            }
        }

        protected void lvPersonal_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        {
            try
            {
                dpPersonal.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
                CargarPersonal();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en paginación: " + ex.Message);
            }
        }

        protected void dpPersonal_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (lvPersonal.Items.Count > 0)
                {
                    dpPersonal.Visible = true;
                }
                else
                {
                    dpPersonal.Visible = false;
                }
            }
            catch
            {
                dpPersonal.Visible = false;
            }
        }

        private void MostrarAlerta(string icono, string titulo, string mensaje)
        {
            string script = $"Swal.fire({{ icon: '{HttpUtility.JavaScriptStringEncode(icono)}', title: '{HttpUtility.JavaScriptStringEncode(titulo)}', text: '{HttpUtility.JavaScriptStringEncode(mensaje)}', background: '#0a0e17', color: '#ffffff', confirmButtonColor: '#00ffc8' }});";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

        private void MostrarMensajeExito(string mensaje)
        {
            string script = $"Swal.fire({{ icon: 'success', title: '¡Listo!', text: '{HttpUtility.JavaScriptStringEncode(mensaje)}', background: '#0a0e17', color: '#ffffff', confirmButtonColor: '#00ffc8', timer: 2000, timerProgressBar: true }});";
            ScriptManager.RegisterStartupScript(this, GetType(), "Exito", script, true);
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            btnTodos_Click(sender, e);
        }
    }
}