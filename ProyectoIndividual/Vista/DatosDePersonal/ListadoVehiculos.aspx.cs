using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Pages
{
    public partial class ListadoVehiculos : Page
    {
        private ListarL LL = new ListarL();
        private EditarL EL = new EditarL();
        private List<vehiculo> listaVehiculos = new List<vehiculo>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarVehiculos();
                ActualizarContador();
            }
        }

        private void CargarVehiculos()
        {
            try
            {
                listaVehiculos = LL.ListarVehiculos();
                lvVehiculos.DataSource = listaVehiculos;
                lvVehiculos.DataBind();
                ActualizarContador();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar vehículos: " + ex.Message);
            }
        }

        private void CargarVehiculosFiltrado(string filtro)
        {
            try
            {
                if (string.IsNullOrEmpty(filtro))
                {
                    CargarVehiculos();
                    return;
                }

                listaVehiculos = LL.BuscarVehiculos(filtro);
                lvVehiculos.DataSource = listaVehiculos;
                lvVehiculos.DataBind();
                ActualizarContador();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al buscar vehículos: " + ex.Message);
            }
        }

        private void ActualizarContador()
        {
            try
            {
                if (lvVehiculos.Items.Count > 0)
                {
                    lblTotalVehiculos.Text = lvVehiculos.Items.Count.ToString();
                }
                else
                {
                    lblTotalVehiculos.Text = "0";
                }
            }
            catch
            {
                lblTotalVehiculos.Text = "0";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            CargarVehiculosFiltrado(filtro);
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarVehiculos();
        }

        protected void lvVehiculos_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument?.ToString(), out int id))
                return;

            try
            {
                switch (e.CommandName)
                {
                    case "Editar":
                        Response.Redirect("~/Vista/DatosDePersonal/EditarVehiculo.aspx?id=" + id);
                        break;

                    case "Desactivar":
                        EL.DesactivarVehiculo(id);
                        MostrarMensajeExito("Vehículo desactivado correctamente");
                        CargarVehiculos();
                        break;

                    case "Reactivar":
                        EL.ActivarVehiculo(id);
                        MostrarMensajeExito("Vehículo reactivado correctamente");
                        CargarVehiculos();
                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al procesar la solicitud: " + ex.Message);
            }
        }

        protected void lvVehiculos_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        {
            try
            {
                dpVehiculos.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
                CargarVehiculos();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en paginación: " + ex.Message);
            }
        }

        protected void dpVehiculos_PreRender(object sender, EventArgs e)
        {
            try
            {
                if (lvVehiculos.Items.Count > 0)
                {
                    dpVehiculos.Visible = true;
                }
                else
                {
                    dpVehiculos.Visible = false;
                }
            }
            catch
            {
                dpVehiculos.Visible = false;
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