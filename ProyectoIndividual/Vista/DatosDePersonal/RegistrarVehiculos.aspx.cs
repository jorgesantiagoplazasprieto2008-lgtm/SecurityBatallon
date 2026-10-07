using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Web;
using System.Web.UI;
using ListItem = System.Web.UI.WebControls.ListItem;
using Personal = ProyectoIndividual.Modelo.Personal;

namespace ProyectoIndividual.Vista.Pages
{
    public partial class RegistrarVehiculos : System.Web.UI.Page
    {
        private RegistrarVehiculoL registrarVehiculoL = new RegistrarVehiculoL();
        private int IdVehiculo => Convert.ToInt32(Request.QueryString["id"] ?? "0");
        protected void Page_Load(object sender, EventArgs e)
        {
            txtPasajeros.Attributes["min"] = "0";
            txtPasajeros.Attributes["oninput"] = "if(this.value < 0 || this.value === '') this.value = 0;";
            if (!IsPostBack)
            {

                CargarTiposVehiculo();
                CargarPersonalDisponible();

                if (IdVehiculo > 0)
                    CargarDatosVehiculo();
            }
        }
        private void CargarTiposVehiculo()
        {
            var Lista = registrarVehiculoL.ListarTiposVehiculo();
            ddlTipoVehiculo.DataSource = Lista;
            ddlTipoVehiculo.DataTextField = "Nombre";
            ddlTipoVehiculo.DataValueField = "Id";
            ddlTipoVehiculo.DataBind();
            ddlTipoVehiculo.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        private void CargarPersonalDisponible()
        {
            try
            {
                var Lista = registrarVehiculoL.ListarPersonalDisponible();

                ddlConductor.DataSource = Lista;
                ddlConductor.DataTextField = "NombreCompletoConCedula";
                ddlConductor.DataValueField = "Id";
                ddlConductor.DataBind();

                // Agregar opción "Sin Conductor" al inicio
                ddlConductor.Items.Insert(0, new ListItem("-- Sin Conductor --", "0"));

                // Si no hay personal disponible, mostrar mensaje
                if (Lista == null || Lista.Count == 0)
                {
                    ddlConductor.Items.Clear();
                    ddlConductor.Items.Insert(0, new ListItem("-- No hay personal disponible --", "0"));
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Error al cargar personal disponible: " + ex.Message, "error");
                ddlConductor.Items.Clear();
                ddlConductor.Items.Insert(0, new ListItem("-- Error al cargar --", "0"));
            }
        }

        private void CargarDatosVehiculo()
        {
            var vehiculo = registrarVehiculoL.ObtenerPorId(IdVehiculo);
            if (vehiculo == null)
            {
                Response.Redirect("~/Vista/DatosDePersonal/ListadoVehiculos.aspx");
                return;
            }
            litTitulo.Text = "Editar Vehículo";            
            txtPlaca.Text = vehiculo.Placa;
            txtModelo.Text = vehiculo.Modelo;
            txtMarca.Text = vehiculo.Marca;
            txtColor.Text = vehiculo.Color;
            txtPasajeros.Text = vehiculo.NumeroPasajeros.ToString();

            if (vehiculo.TipoVehiculo != null)
            {
                ListItem tipoItem = ddlTipoVehiculo.Items.FindByValue(vehiculo.TipoVehiculo.Id.ToString());
                if (tipoItem != null) tipoItem.Selected = true;
            }           
            
        }
        private string EscaparJs(string texto)
        {
            return HttpUtility.JavaScriptStringEncode(texto ?? "");
        }
        private void MostrarSwal(string titulo, string mensaje, string tipo)
        {
            // tipo: "success" | "error" | "warning" | "info"
            string script = $@"
        Swal.fire({{
            title: '{EscaparJs(titulo)}',
            text: '{EscaparJs(mensaje)}',
            icon: '{tipo}',
            confirmButtonColor: '#198754'
        }});";

            ScriptManager.RegisterStartupScript(this, GetType(), "swal", script, true);
        }
        private void LimpiarFormulario()
        {            
            txtPlaca.Text = "";
            txtModelo.Text = "";
            txtMarca.Text = "";
            txtPasajeros.Text = "";
            ddlTipoVehiculo.SelectedIndex = 0;
            ddlConductor.SelectedIndex = 0;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPasajeros.Text.Trim(), out int pasajeros))
            {
                MostrarSwal("Error", "El número de pasajeros debe ser un valor numérico.", "error");
                return;
            }
            if (!int.TryParse(ddlTipoVehiculo.SelectedValue, out int idTipo) || idTipo == 0)
            {
                MostrarSwal("Error", "Debe seleccionar un tipo de vehículo.", "error");
                return;
            }
            int idConductor = Convert.ToInt32(ddlConductor.SelectedValue);

            var nuevoVehiculo = new vehiculo
            {
                Id = IdVehiculo,                
                Placa = txtPlaca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Marca = txtMarca.Text.Trim(),
                NumeroPasajeros = pasajeros,
                Color = txtColor.Text.Trim(),
                TipoVehiculo = new TipoVehiculo
                {
                    Id = Convert.ToInt32(ddlTipoVehiculo.SelectedValue)
                }
            };

            var nuevoConductor = new AsignacionPersonalVehiculo
            {
                personal = ddlConductor.SelectedIndex > 0 ? new Personal { Id = idConductor } : null
            };

            var (ok, mensaje) = registrarVehiculoL.RegistrarVehiculo(nuevoVehiculo, nuevoConductor);

            if (ok && IdVehiculo == 0)
                LimpiarFormulario();

            MostrarSwal(ok ? "¡Listo!" : "Error", mensaje, ok ? "success" : "error");
        }
    }
}