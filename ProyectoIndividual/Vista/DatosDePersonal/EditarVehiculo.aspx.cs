using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Pages
{
    public partial class EditarVehiculo : System.Web.UI.Page
    {
        private readonly EditarL EL = new EditarL();
        private int IdVehiculo => Convert.ToInt32(Request.QueryString["id"] ?? "0");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IdVehiculo <= 0)
            {
                Response.Redirect("~/Vista/DatosDePersonal/ListadoVehiculos.aspx");
                return;
            }

            txtPasajeros.Attributes["min"] = "0";
            txtPasajeros.Attributes["oninput"] = "if(this.value < 0 || this.value === '') this.value = 0;";

            if (!IsPostBack)
            {
                CargarTiposVehiculo();
                CargarConductores();
                CargarDatos();
            }
        }

        private void CargarTiposVehiculo()
        {
            try
            {
                List<TipoVehiculo> dt = EL.ListarTiposVehiculo();
                ddlTipoVehiculo.DataSource = dt;
                ddlTipoVehiculo.DataTextField = "Nombre";
                ddlTipoVehiculo.DataValueField = "Id";
                ddlTipoVehiculo.DataBind();
                ddlTipoVehiculo.Items.Insert(0, new ListItem("-- Selecciona --", "0"));
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Error al cargar tipos de vehículo: " + ex.Message, "error");
            }
        }

        private void CargarConductores()
        {
            try
            {
                List<Personal> dt = EL.ListarPersonalDisponible();
                ddlConductor.DataSource = dt;
                ddlConductor.DataTextField = "NombreCompletoConCedula";
                ddlConductor.DataValueField = "Id";
                ddlConductor.DataBind();
                ddlConductor.Items.Insert(0, new ListItem("-- Sin asignar --", "0"));
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Error al cargar conductores: " + ex.Message, "error");
                ddlConductor.Items.Clear();
                ddlConductor.Items.Insert(0, new ListItem("-- Sin asignar --", "0"));
            }
        }

        private void CargarDatos()
        {
            try
            {
                vehiculo v = EL.ObtenerVPorIdConAsignacion(IdVehiculo);

                if (v == null)
                {
                    Response.Redirect("~/Vista/DatosDePersonal/ListadoVehiculos.aspx");
                    return;
                }

                // Mostrar ID del vehículo
                litIdVehiculo.Text = IdVehiculo.ToString();

                // Campos de solo lectura
                txtVIN.Text = v.Id.ToString();
                txtPlaca.Text = v.Placa;

                // Campos editables
                txtMarca.Text = v.Marca;
                txtModelo.Text = v.Modelo;
                txtColor.Text = v.Color; // NUEVO: Cargar color
                txtPasajeros.Text = v.NumeroPasajeros.ToString();

                // Seleccionar tipo de vehículo
                if (v.TipoVehiculo != null)
                {
                    ListItem tipoItem = ddlTipoVehiculo.Items.FindByValue(v.TipoVehiculo.Id.ToString());
                    if (tipoItem != null)
                        tipoItem.Selected = true;
                }

                // Cargar conductor desde la asignación
                if (v.AsignacionActual != null && v.AsignacionActual.personal != null)
                {
                    int idConductor = v.AsignacionActual.personal.Id;
                    ListItem conductorItem = ddlConductor.Items.FindByValue(idConductor.ToString());
                    if (conductorItem != null)
                        conductorItem.Selected = true;
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Error al cargar datos del vehículo: " + ex.Message, "error");
            }
        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MostrarSwal("Error", "El campo Marca es obligatorio.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtModelo.Text))
                {
                    MostrarSwal("Error", "El campo Modelo es obligatorio.", "error");
                    return;
                }

                // NUEVO: Validar Color
                if (string.IsNullOrWhiteSpace(txtColor.Text))
                {
                    MostrarSwal("Error", "El campo Color es obligatorio.", "error");
                    return;
                }

                if (!int.TryParse(txtPasajeros.Text.Trim(), out int pasajeros) || pasajeros < 0)
                {
                    MostrarSwal("Error", "El número de pasajeros debe ser un valor numérico mayor o igual a 0.", "error");
                    return;
                }

                if (!int.TryParse(ddlTipoVehiculo.SelectedValue, out int idTipo) || idTipo == 0)
                {
                    MostrarSwal("Error", "Debe seleccionar un tipo de vehículo.", "error");
                    return;
                }

                // Crear objeto vehiculo con todos los campos
                var vehiculo = new vehiculo
                {
                    Id = IdVehiculo,
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    Color = txtColor.Text.Trim(), // NUEVO: Asignar color
                    NumeroPasajeros = pasajeros,
                    TipoVehiculo = new TipoVehiculo { Id = idTipo },
                    Placa = txtPlaca.Text
                };

                // Crear la asignación de conductor
                AsignacionPersonalVehiculo asignacion = null;
                if (!string.IsNullOrEmpty(ddlConductor.SelectedValue) && ddlConductor.SelectedValue != "0")
                {
                    int idConductor = Convert.ToInt32(ddlConductor.SelectedValue);
                    asignacion = new AsignacionPersonalVehiculo
                    {
                        personal = new Personal { Id = idConductor },
                        vehiculo = new vehiculo { Id = IdVehiculo },
                        Rol = "Conductor",
                        Estado = "ACTIVA",
                        FechaInicio = DateTime.Now
                    };
                }

                // Actualizar el vehículo
                var (ok, mensaje) = EL.ActualizarVehiculo(vehiculo, asignacion);
                MostrarSwal(ok ? "¡Listo!" : "Error", mensaje, ok ? "success" : "error");
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Ocurrió un error al guardar: " + ex.Message, "error");
            }
        }

        // ===== MÉTODOS AUXILIARES =====

        private string EscaparJs(string texto)
        {
            return HttpUtility.JavaScriptStringEncode(texto ?? "");
        }

        private void MostrarSwal(string titulo, string mensaje, string tipo)
        {
            string script = $@"
                Swal.fire({{
                    title: '{EscaparJs(titulo)}',
                    text: '{EscaparJs(mensaje)}',
                    icon: '{tipo}',
                    confirmButtonColor: '#d4af37',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonText: 'Aceptar'
                }});";

            ScriptManager.RegisterStartupScript(this, GetType(), "swal", script, true);
        }
    }
}