using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Monitoreo
{
    public partial class ControlAccesoVehicular : System.Web.UI.Page
    {
        private ControlAccesoVehicularL logicaVehicular;

        public ControlAccesoVehicular()
        {
            logicaVehicular = new ControlAccesoVehicularL();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUltimosMovimientos();
            }
        }

        protected void btnBuscarPlaca_Click(object sender, EventArgs e)
        {
            try
            {
                OcultarAlerta();
                string placa = txtPlacaBuscar.Text;

                if (string.IsNullOrWhiteSpace(placa))
                {
                    MostrarAlerta("Debe ingresar el número de placa a consultar.", "warning");
                    pnlDetalleVehiculo.Visible = false;
                    return;
                }

                vehiculo v = logicaVehicular.BuscarVehiculoPorPlaca(placa);

                if (v == null)
                {
                    MostrarAlerta($"No se encontró ningún vehículo registrado con la placa {placa.ToUpper()}.", "danger");
                    pnlDetalleVehiculo.Visible = false;
                    ViewState["IdVehiculo"] = null;
                    ViewState["VehiculoActivo"] = null;
                    return;
                }

                ViewState["IdVehiculo"] = v.Id;
                ViewState["VehiculoActivo"] = v.Activo;
                lblPlacaDisplay.Text = v.Placa.ToUpper();
                lblMarca.Text = string.IsNullOrEmpty(v.Marca) ? "N/A" : v.Marca;
                lblModelo.Text = string.IsNullOrEmpty(v.Modelo) ? "N/A" : v.Modelo;
                lblColor.Text = string.IsNullOrEmpty(v.Color) ? "N/A" : v.Color;
                lblTipoVehiculo.Text = v.TipoVehiculo != null ? v.TipoVehiculo.Nombre : "N/A";
                lblConductorHabitual.Text = string.IsNullOrEmpty(v.Conductor) ? "Sin conductor asignado" : v.Conductor;

                string estado = logicaVehicular.ObtenerEstadoActual(v.Id);

                // Comprobación de disponibilidad (Vehículos desactivados)
                if (!v.Activo)
                {
                    lblDisponibilidad.Text = "<span class='badge bg-danger'><i class='fa-solid fa-ban me-1'></i>NO DISPONIBLE (DESACTIVADO)</span>";

                    if (estado == "DENTRO")
                    {
                        lblEstadoActualBadge.Text = "NO DISPONIBLE (DENTRO)";
                        lblEstadoActualBadge.CssClass = "badge-inactivo";
                        btnRegistrarEntrada.Enabled = false;
                        btnRegistrarSalida.Enabled = true;
                        MostrarAlerta($"⚠️ VEHÍCULO DESACTIVADO DENTRO DE LA BASE: La placa {v.Placa.ToUpper()} figura dentro de las instalaciones pero fue dada de baja o desactivada. Únicamente se autoriza registrar su SALIDA.", "warning");
                    }
                    else
                    {
                        lblEstadoActualBadge.Text = "NO DISPONIBLE";
                        lblEstadoActualBadge.CssClass = "badge-inactivo";
                        btnRegistrarEntrada.Enabled = false;
                        btnRegistrarSalida.Enabled = false;
                        MostrarAlerta($"⛔ VEHÍCULO NO DISPONIBLE: El vehículo con placa {v.Placa.ToUpper()} se encuentra DESACTIVADO en el sistema. Prohibido el ingreso a las instalaciones.", "danger");
                    }
                }
                else
                {
                    lblDisponibilidad.Text = "<span class='badge bg-success'><i class='fa-solid fa-circle-check me-1'></i>DISPONIBLE (HABILITADO)</span>";
                    lblEstadoActualBadge.Text = estado;
                    lblEstadoActualBadge.CssClass = estado == "DENTRO" ? "badge-dentro" : "badge-fuera";

                    // Habilitar / Deshabilitar botones de entrada/salida según estado
                    btnRegistrarEntrada.Enabled = (estado != "DENTRO");
                    btnRegistrarSalida.Enabled = (estado != "FUERA");
                }

                pnlDetalleVehiculo.Visible = true;
                txtCedulaConductor.Text = "";
                lblNombreConductorActual.Text = "";
                txtObservaciones.Text = "";
            }
            catch (Exception ex)
            {
                MostrarAlerta($"Error al consultar vehículo: {ex.Message}", "danger");
            }
        }

        protected void btnValidarConductor_Click(object sender, EventArgs e)
        {
            try
            {
                string cedula = txtCedulaConductor.Text;

                if (string.IsNullOrWhiteSpace(cedula))
                {
                    lblNombreConductorActual.Text = "⚠️ Ingrese un número de cédula válido.";
                    ViewState["IdPersonalConductor"] = null;
                    return;
                }

                Personal p = logicaVehicular.BuscarConductorPorDocumento(cedula);

                if (p != null)
                {
                    lblNombreConductorActual.Text = $"✅ Conductor Identificado: {p.Nombres} {p.Apellidos} ({p.TipoPersonal?.Nombre ?? "Personal"})";
                    ViewState["IdPersonalConductor"] = p.Id;
                }
                else
                {
                    lblNombreConductorActual.Text = "❌ No se encontró personal militar/civil con esa cédula.";
                    ViewState["IdPersonalConductor"] = null;
                }
            }
            catch (Exception ex)
            {
                lblNombreConductorActual.Text = $"Error: {ex.Message}";
            }
        }

        protected void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            ProcesarMovimiento("ENTRADA");
        }

        protected void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            ProcesarMovimiento("SALIDA");
        }

        private void ProcesarMovimiento(string tipoMovimiento)
        {
            try
            {
                OcultarAlerta();

                if (ViewState["IdVehiculo"] == null)
                {
                    MostrarAlerta("Debe seleccionar primero un vehículo válido.", "warning");
                    return;
                }

                if (tipoMovimiento == "ENTRADA")
                {
                    bool vehiculoActivo = ViewState["VehiculoActivo"] == null || Convert.ToBoolean(ViewState["VehiculoActivo"]);
                    if (!vehiculoActivo)
                    {
                        MostrarAlerta("⛔ ACCESO DENEGADO: El vehículo se encuentra DESACTIVADO y NO DISPONIBLE para ingresar a las instalaciones.", "danger");
                        return;
                    }
                }

                int idVehiculo = Convert.ToInt32(ViewState["IdVehiculo"]);
                int? idConductor = ViewState["IdPersonalConductor"] != null ? (int?)Convert.ToInt32(ViewState["IdPersonalConductor"]) : null;

                int pasajeros = 1;
                int.TryParse(txtNumeroPasajeros.Text, out pasajeros);
                if (pasajeros < 1) pasajeros = 1;

                int idPuntoControl = Convert.ToInt32(ddlPuntoControl.SelectedValue);
                string observaciones = txtObservaciones.Text;

                var (exito, mensaje) = logicaVehicular.RegistrarAccesoVehicular(
                    idVehiculo,
                    idConductor,
                    tipoMovimiento,
                    pasajeros,
                    observaciones,
                    idPuntoControl
                );

                if (exito)
                {
                    MostrarAlerta(mensaje, "success");
                    btnBuscarPlaca_Click(null, null); // Refrescar estado del vehículo
                    CargarUltimosMovimientos();
                }
                else
                {
                    MostrarAlerta(mensaje, "warning");
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta($"Error al registrar el movimiento: {ex.Message}", "danger");
            }
        }

        private void CargarUltimosMovimientos()
        {
            try
            {
                List<RegistroAccesoVehicular> movimientos = logicaVehicular.ObtenerUltimosMovimientos(10);
                gvUltimosMovimientos.DataSource = movimientos;
                gvUltimosMovimientos.DataBind();
            }
            catch
            {
                // Manejo silencioso en caso de no haber datos previos
            }
        }

        private void MostrarAlerta(string mensaje, string tipo)
        {
            pnlAlerta.Visible = true;
            pnlAlerta.CssClass = $"alert alert-{tipo} alert-dismissible fade show";
            lblMensajeAlerta.Text = mensaje;
        }

        private void OcultarAlerta()
        {
            pnlAlerta.Visible = false;
            lblMensajeAlerta.Text = "";
        }
    }
}
