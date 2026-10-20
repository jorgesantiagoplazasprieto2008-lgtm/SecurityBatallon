using ClosedXML.Excel;
using Newtonsoft.Json;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Monitoreo
{
    public partial class ReportesDeIngreso : System.Web.UI.Page
    {
        private readonly ReportesL reportesL = new ReportesL();
        private readonly AuditoriaBiometricaL auditoriaBiometricaL = new AuditoriaBiometricaL();
        private readonly ReconocimientoFacialL reconocimientoFacialL = new ReconocimientoFacialL();

        // Variables para tabs
        private const string TAB_ACCESOS = "accesos";
        private const string TAB_PERSONAL = "personal";
        private const string TAB_VEHICULOS = "vehiculos";
        private const string TAB_BIOMETRIA = "biometria";
        private string TabActual = TAB_ACCESOS;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Establecer fechas por defecto (últimos 7 días)
                txtFechaInicio.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                txtFechaFin.Text = DateTime.Now.ToString("yyyy-MM-dd");

                txtFechaInicioBio.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                txtFechaFinBio.Text = DateTime.Now.ToString("yyyy-MM-dd");

                // Mostrar tab de accesos por defecto
                TabActual = TAB_ACCESOS;
                MostrarTab(TabActual);

                CargarReportes();
                CargarPersonalRegistrado();
                CargarVehiculosRegistrados();
                CargarDiagnosticoMotor();

                RegistrarScriptsGraficos();
            }
        }

        // ============================================
        // CARGAR REPORTES DE ACCESOS
        // ============================================
        private void CargarReportes()
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicio.Text);

                if (!string.IsNullOrEmpty(txtFechaFin.Text))
                    fechaFin = DateTime.Parse(txtFechaFin.Text).AddDays(1).AddSeconds(-1);

                string tipoAcceso = ddlTipoAcceso.SelectedValue;

                // Cargar estadísticas
                var estadisticas = reportesL.ObtenerEstadisticas(fechaInicio, fechaFin);
                lblTotalAccesos.Text = estadisticas.TotalAccesos.ToString("N0");
                lblEntradas.Text = estadisticas.Entradas.ToString("N0");
                lblSalidas.Text = estadisticas.Salidas.ToString("N0");
                lblPersonalUnico.Text = estadisticas.PersonalUnico.ToString("N0");

                lblTrendTotal.Text = estadisticas.TrendTotal.ToString("0.#") + "%";
                lblTrendEntradas.Text = estadisticas.TrendEntradas.ToString("0.#") + "%";
                lblTrendSalidas.Text = estadisticas.TrendSalidas.ToString("0.#") + "%";
                lblTrendPersonal.Text = estadisticas.TrendPersonal.ToString("0.#") + "%";

                // Cargar tabla
                DataTable dt = reportesL.ObtenerAccesos(fechaInicio, fechaFin, tipoAcceso);
                gvAccesos.DataSource = dt;
                gvAccesos.DataBind();

                // Actualizar contador
                lblTotalRegistros.Text = dt.Rows.Count + " registros";

                // Última actualización
                var ultima = reportesL.ObtenerUltimaActualizacion();
                lblUltimaActualizacion.Text = ultima.HasValue ?
                    ultima.Value.ToString("dd/MM/yyyy HH:mm") : "Sin datos";

                // Actualizar fecha actual
                lblFechaActual.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy");

                // Registrar datos para gráficos
                RegistrarScriptsGraficos();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar reportes: " + ex.Message);
                MostrarAlerta("error", "Error", "Error al cargar reportes: " + ex.Message);
            }
        }

        // ============================================
        // CARGAR PERSONAL REGISTRADO
        // ============================================
        private void CargarPersonalRegistrado()
        {
            try
            {
                // Estadísticas
                var statsPersonal = reportesL.ObtenerEstadisticasPersonal();
                lblTotalPersonal.Text = statsPersonal.total.ToString("N0");
                lblPersonalActivo.Text = statsPersonal.activos.ToString("N0");
                lblPersonalInactivo.Text = statsPersonal.inactivos.ToString("N0");
                lblUnidades.Text = statsPersonal.unidades.ToString("N0");

                // Tabla de personal
                DataTable dtPersonal = reportesL.ObtenerPersonalRegistrado(null, null, txtFiltroPersonal.Text.Trim());
                gvPersonal.DataSource = dtPersonal;
                gvPersonal.DataBind();

                // Actualizar contador
                lblTotalPersonalRegistros.Text = dtPersonal.Rows.Count + " registros";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar personal: " + ex.Message);
                MostrarAlerta("error", "Error", "Error al cargar personal: " + ex.Message);
            }
        }

        // ============================================
        // CARGAR VEHÍCULOS REGISTRADOS
        // ============================================
        private void CargarVehiculosRegistrados()
        {
            try
            {
                // Estadísticas
                var statsVehiculos = reportesL.ObtenerEstadisticasVehiculos();
                lblTotalVehiculos.Text = statsVehiculos.total.ToString("N0");
                lblVehiculosActivo.Text = statsVehiculos.activos.ToString("N0");
                lblVehiculosInactivo.Text = statsVehiculos.inactivos.ToString("N0");
                lblTiposVehiculos.Text = statsVehiculos.tipos.ToString("N0");

                // Tabla de vehículos
                DataTable dtVehiculos = reportesL.ObtenerVehiculosRegistrados(null, null, txtFiltroVehiculo.Text.Trim());
                gvVehiculos.DataSource = dtVehiculos;
                gvVehiculos.DataBind();

                // Actualizar contador
                lblTotalVehiculosRegistros.Text = dtVehiculos.Rows.Count + " registros";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar vehículos: " + ex.Message);
                MostrarAlerta("error", "Error", "Error al cargar vehículos: " + ex.Message);
            }
        }

        // ============================================
        // REGISTRAR SCRIPTS PARA GRÁFICOS
        // ============================================
        private void RegistrarScriptsGraficos()
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicio.Text);

                if (!string.IsNullOrEmpty(txtFechaFin.Text))
                    fechaFin = DateTime.Parse(txtFechaFin.Text).AddDays(1).AddSeconds(-1);

                var datos = reportesL.ObtenerDatosGraficoBarras(fechaInicio, fechaFin);

                string jsonDatos = JsonConvert.SerializeObject(new
                {
                    labels = datos.Labels ?? new string[0],
                    values = datos.Values ?? new int[0],
                    entradas = datos.Entradas ?? new int[] { 0, 0 }
                });

                string script = $@"
                    var datosGraficos = {jsonDatos};
                    
                    function initCharts() {{
                        try {{
                            var ctx1 = document.getElementById('chartAccesosDiarios');
                            if (ctx1) {{
                                new Chart(ctx1.getContext('2d'), {{
                                    type: 'bar',
                                    data: {{
                                        labels: datosGraficos.labels,
                                        datasets: [{{
                                            label: 'Accesos',
                                            data: datosGraficos.values,
                                            backgroundColor: 'rgba(0, 255, 200, 0.6)',
                                            borderColor: '#00ffc8',
                                            borderWidth: 2,
                                            borderRadius: 5
                                        }}]
                                    }},
                                    options: {{
                                        responsive: true,
                                        maintainAspectRatio: true,
                                        plugins: {{
                                            legend: {{
                                                labels: {{
                                                    color: 'rgba(255,255,255,0.7)',
                                                    font: {{ family: 'Poppins', size: 12 }}
                                                }}
                                            }}
                                        }},
                                        scales: {{
                                            x: {{
                                                grid: {{ color: 'rgba(255,255,255,0.05)' }},
                                                ticks: {{ color: 'rgba(255,255,255,0.5)' }}
                                            }},
                                            y: {{
                                                grid: {{ color: 'rgba(255,255,255,0.05)' }},
                                                ticks: {{ color: 'rgba(255,255,255,0.5)', stepSize: 1 }}
                                            }}
                                        }}
                                    }}
                                }});
                                console.log('✅ Gráfico de barras creado');
                            }}
                            
                            var ctx2 = document.getElementById('chartDistribucion');
                            if (ctx2) {{
                                new Chart(ctx2.getContext('2d'), {{
                                    type: 'doughnut',
                                    data: {{
                                        labels: ['Entradas', 'Salidas'],
                                        datasets: [{{
                                            data: datosGraficos.entradas,
                                            backgroundColor: ['rgba(0, 255, 200, 0.7)', 'rgba(255, 107, 107, 0.7)'],
                                            borderColor: ['#00ffc8', '#ff6b6b'],
                                            borderWidth: 2
                                        }}]
                                    }},
                                    options: {{
                                        responsive: true,
                                        maintainAspectRatio: true,
                                        plugins: {{
                                            legend: {{
                                                position: 'bottom',
                                                labels: {{
                                                    color: 'rgba(255,255,255,0.7)',
                                                    font: {{ family: 'Poppins', size: 12 }},
                                                    padding: 20
                                                }}
                                            }}
                                        }}
                                    }}
                                }});
                                console.log('✅ Gráfico de dona creado');
                            }}
                        }} catch (error) {{
                            console.error('❌ Error al crear gráficos:', error);
                        }}
                    }}
                    
                    if (document.readyState === 'complete') {{
                        initCharts();
                    }} else {{
                        document.addEventListener('DOMContentLoaded', initCharts);
                    }}
                ";

                ScriptManager.RegisterStartupScript(this, GetType(), "Graficos", script, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al registrar scripts de gráficos: " + ex.Message);
            }
        }

        // ============================================
        // MÉTODO PARA OBTENER DATOS DE GRÁFICOS (DESDE ASPX)
        // ============================================
        public string ObtenerDatosGraficos()
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicio.Text);

                if (!string.IsNullOrEmpty(txtFechaFin.Text))
                    fechaFin = DateTime.Parse(txtFechaFin.Text).AddDays(1).AddSeconds(-1);

                var datos = reportesL.ObtenerDatosGraficoBarras(fechaInicio, fechaFin);

                var resultado = new
                {
                    labels = datos.Labels ?? new string[0],
                    values = datos.Values ?? new int[0],
                    entradas = datos.Entradas ?? new int[] { 0, 0 }
                };

                return JsonConvert.SerializeObject(resultado);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener datos de gráficos: {ex.Message}");
                return "{\"labels\":[],\"values\":[],\"entradas\":[0,0]}";
            }
        }

        // ============================================
        // EVENTOS DE TABS
        // ============================================
        protected void btnTabAccesos_Click(object sender, EventArgs e)
        {
            TabActual = TAB_ACCESOS;
            MostrarTab(TabActual);
            CargarReportes();
        }

        protected void btnTabPersonal_Click(object sender, EventArgs e)
        {
            TabActual = TAB_PERSONAL;
            MostrarTab(TabActual);
            CargarPersonalRegistrado();
        }

        protected void btnTabVehiculos_Click(object sender, EventArgs e)
        {
            TabActual = TAB_VEHICULOS;
            MostrarTab(TabActual);
            CargarVehiculosRegistrados();
        }

        protected void btnTabBiometria_Click(object sender, EventArgs e)
        {
            TabActual = TAB_BIOMETRIA;
            MostrarTab(TabActual);
            CargarAuditoriaBiometrica();
        }

        private void MostrarTab(string tab)
        {
            // Ocultar todos los tabs usando JavaScript
            string script = @"
                // Ocultar todos los tabs
                document.querySelectorAll('.tab-content').forEach(function(el) {
                    el.classList.remove('active');
                });
                
                // Remover clase active de todos los botones
                document.querySelectorAll('.btn-military-tab').forEach(function(el) {
                    el.classList.remove('active');
                });
            ";

            // Mostrar el tab seleccionado
            switch (tab)
            {
                case TAB_ACCESOS:
                    script += "document.getElementById('tabAccesos').classList.add('active');";
                    script += "document.querySelector('.btn-military-tab:nth-child(1)').classList.add('active');";
                    break;
                case TAB_PERSONAL:
                    script += "document.getElementById('tabPersonal').classList.add('active');";
                    script += "document.querySelector('.btn-military-tab:nth-child(2)').classList.add('active');";
                    break;
                case TAB_VEHICULOS:
                    script += "document.getElementById('tabVehiculos').classList.add('active');";
                    script += "document.querySelector('.btn-military-tab:nth-child(3)').classList.add('active');";
                    break;
                case TAB_BIOMETRIA:
                    script += "document.getElementById('tabBiometria').classList.add('active');";
                    script += "document.querySelector('.btn-military-tab:nth-child(4)').classList.add('active');";
                    break;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "MostrarTab", script, true);
        }

        // ============================================
        // CARGAR AUDITORÍA FORENSE BIOMÉTRICA (TAB 4)
        // ============================================
        private void CargarAuditoriaBiometrica()
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicioBio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicioBio.Text);

                if (!string.IsNullOrEmpty(txtFechaFinBio.Text))
                    fechaFin = DateTime.Parse(txtFechaFinBio.Text).AddDays(1).AddSeconds(-1);

                string resultadoFiltro = ddlResultadoBio.SelectedValue;
                string docFiltro = txtFiltroDocBio.Text.Trim();

                // Cargar métricas tácticas forenses
                var stats = auditoriaBiometricaL.ObtenerEstadisticas(fechaInicio);
                lblBioTotal.Text = stats.totalEscaneos.ToString("N0");
                lblBioExitosos.Text = stats.exitosos.ToString("N0");
                lblBioSpoofing.Text = stats.spoofingBloqueados.ToString("N0");
                lblBioDenegados.Text = stats.denegados.ToString("N0");

                // Cargar listado forense
                var lista = auditoriaBiometricaL.ConsultarAuditorias(fechaInicio, fechaFin, resultadoFiltro, docFiltro, 100);
                gvAuditoriaBiometrica.DataSource = lista;
                gvAuditoriaBiometrica.DataBind();

                lblTotalBioRegistros.Text = lista.Count + " registros";

                // Refrescar diagnóstico del motor LBPH
                CargarDiagnosticoMotor();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar auditoría biométrica: " + ex.Message);
                MostrarAlerta("error", "Error Forense", "No se pudo cargar la auditoría biométrica: " + ex.Message);
            }
        }

        private void CargarDiagnosticoMotor()
        {
            try
            {
                var diag = reconocimientoFacialL.ObtenerDiagnosticoMotor();
                lblMotorPersonalCount.Text = diag.TotalPersonalEnrolado.ToString("N0");
                lblMotorMuestrasCount.Text = diag.TotalFotosMuestras.ToString("N0");
                lblMotorTamano.Text = diag.TamanoFormateado;
                lblMotorFecha.Text = diag.FechaUltimoEntrenamiento.HasValue
                    ? diag.FechaUltimoEntrenamiento.Value.ToString("dd/MM/yyyy HH:mm")
                    : "No compilado";

                if (diag.ModeloCompilado)
                {
                    lblMotorEstadoBadge.Text = diag.CacheEnMemoriaActiva ? "ÓPTIMO (Caché Activa)" : "OPERACIONAL (En Disco)";
                    lblMotorEstadoBadge.CssClass = diag.CacheEnMemoriaActiva ? "badge bg-success" : "badge bg-info";
                }
                else
                {
                    lblMotorEstadoBadge.Text = "REQUIERE_ENTRENAMIENTO";
                    lblMotorEstadoBadge.CssClass = "badge bg-danger";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar diagnóstico motor: " + ex.Message);
            }
        }

        protected void btnSincronizarMotor_Click(object sender, EventArgs e)
        {
            try
            {
                var res = reconocimientoFacialL.SincronizarYEntrenarConFotosPersonal();
                TabActual = TAB_BIOMETRIA;
                MostrarTab(TabActual);
                CargarAuditoriaBiometrica();

                MostrarAlerta(res.Exitoso ? "success" : "warning", "Sincronización del Motor", res.Mensaje);
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al sincronizar el motor: " + ex.Message);
            }
        }

        protected void btnExportarBioExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicioBio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicioBio.Text);

                if (!string.IsNullOrEmpty(txtFechaFinBio.Text))
                    fechaFin = DateTime.Parse(txtFechaFinBio.Text).AddDays(1).AddSeconds(-1);

                string resultadoFiltro = ddlResultadoBio.SelectedValue;
                string docFiltro = txtFiltroDocBio.Text.Trim();

                var lista = auditoriaBiometricaL.ConsultarAuditorias(fechaInicio, fechaFin, resultadoFiltro, docFiltro, 1000);

                if (lista == null || lista.Count == 0)
                {
                    MostrarAlerta("warning", "Sin Datos", "No existen registros biométricos forenses para el rango de fechas seleccionado.");
                    return;
                }

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Auditoria_Biometrica");

                    // 1. Encabezado Oficial Militar
                    ws.Cell(1, 1).Value = "FUERZAS MILITARES DE COLOMBIA - EJÉRCITO NACIONAL";
                    ws.Cell(1, 1).Style.Font.Bold = true;
                    ws.Cell(1, 1).Style.Font.FontSize = 14;
                    ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(1, 1, 1, 13).Merge();

                    ws.Cell(2, 1).Value = "BATALLÓN DE DRONES - ACTA PERICIAL DE AUDITORÍA FORENSE BIOMÉTRICA";
                    ws.Cell(2, 1).Style.Font.Bold = true;
                    ws.Cell(2, 1).Style.Font.FontSize = 12;
                    ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(2, 1).Style.Font.FontColor = XLColor.FromArgb(0, 100, 80);
                    ws.Range(2, 1, 2, 13).Merge();

                    // Metadatos
                    string usuarioGenerador = Session["NombreUsuario"]?.ToString() ?? Session["Usuario"]?.ToString() ?? "Comando de Guardia";
                    ws.Cell(3, 1).Value = $"Fecha de Emisión: {DateTime.Now:dd/MM/yyyy HH:mm:ss} | Oficial / Operador: {usuarioGenerador} | Clasificación: USO EXCLUSIVO SEGURIDAD MILITAR";
                    ws.Cell(3, 1).Style.Font.Italic = true;
                    ws.Cell(3, 1).Style.Font.FontSize = 9;
                    ws.Range(3, 1, 3, 13).Merge();

                    // Resumen KPI en Excel
                    var stats = auditoriaBiometricaL.ObtenerEstadisticas(fechaInicio);
                    ws.Cell(4, 1).Value = $"Métricas: Total Eventos: {stats.totalEscaneos} | Autorizados LBPH: {stats.exitosos} | Ataques Spoofing Bloqueados: {stats.spoofingBloqueados} | Denegados: {stats.denegados}";
                    ws.Cell(4, 1).Style.Font.Bold = true;
                    ws.Cell(4, 1).Style.Font.FontSize = 9;
                    ws.Cell(4, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(240, 245, 245);
                    ws.Range(4, 1, 4, 13).Merge();

                    int startRow = 6;
                    string[] headers = new string[]
                    {
                        "ID CUSTODIA", "FECHA / HORA", "DOC. EVALUADO", "PERSONAL IDENTIFICADO",
                        "GRADO / UNIDAD", "RESULTADO", "MÉTODO", "CHI-SQUARE",
                        "CONFIANZA %", "LIVENESS INDEX", "OPERADOR", "IP TERMINAL", "DETALLE FORENSE"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = ws.Cell(startRow, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 9;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(26, 37, 48); // Dark Navy militar
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    }

                    // Filas de Datos
                    for (int i = 0; i < lista.Count; i++)
                    {
                        var ev = lista[i];
                        int r = startRow + 1 + i;

                        ws.Cell(r, 1).Value = $"BIO-{ev.Id:D5}";
                        ws.Cell(r, 2).Value = ev.Fecha.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cell(r, 3).Value = ev.DocumentoEvaluado ?? "NO IDENTIFICADO";
                        ws.Cell(r, 4).Value = ev.NombrePersonal ?? "---";
                        ws.Cell(r, 5).Value = ev.GradoUnidadPersonal ?? "---";
                        ws.Cell(r, 6).Value = ev.ResultadoValidacion;
                        ws.Cell(r, 7).Value = ev.MetodoValidacion;
                        ws.Cell(r, 8).Value = ev.DistanciaChi2.HasValue ? ev.DistanciaChi2.Value.ToString("F2") : "---";
                        ws.Cell(r, 9).Value = ev.ConfianzaBiometrica.HasValue ? $"{ev.ConfianzaBiometrica.Value:F1}%" : "---";
                        ws.Cell(r, 10).Value = $"{ev.IndiceVida:F2}%";
                        ws.Cell(r, 11).Value = ev.NombreOperador ?? "Sistema Automático";
                        ws.Cell(r, 12).Value = ev.IpTerminal ?? "---";
                        ws.Cell(r, 13).Value = ev.Observaciones ?? ev.DetallePruebaVida ?? "---";

                        // Formato de resultado
                        var resCell = ws.Cell(r, 6);
                        if (ev.ResultadoValidacion == "EXITOSO")
                        {
                            resCell.Style.Fill.BackgroundColor = XLColor.FromArgb(212, 237, 218); // Verde suave
                            resCell.Style.Font.FontColor = XLColor.FromArgb(21, 87, 36);
                        }
                        else if (ev.ResultadoValidacion == "SPOOFING_RECHAZADO")
                        {
                            resCell.Style.Fill.BackgroundColor = XLColor.FromArgb(248, 215, 218); // Rojo alerta
                            resCell.Style.Font.FontColor = XLColor.FromArgb(114, 28, 36);
                            resCell.Style.Font.Bold = true;
                        }
                        else if (ev.ResultadoValidacion == "NO_COINCIDE")
                        {
                            resCell.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 243, 205); // Amarillo / Naranja
                            resCell.Style.Font.FontColor = XLColor.FromArgb(133, 100, 4);
                        }

                        // Bordes
                        for (int col = 1; col <= headers.Length; col++)
                        {
                            ws.Cell(r, col).Style.Border.OutsideBorder = XLBorderStyleValues.Hair;
                            ws.Cell(r, col).Style.Font.FontSize = 9;
                        }
                    }

                    ws.Columns().AdjustToContents();
                    ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var ms = new MemoryStream())
                    {
                        workbook.SaveAs(ms);
                        byte[] bytes = ms.ToArray();

                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("Content-Disposition", $"attachment; filename=Informe_Pericial_Biometrico_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                        Response.BinaryWrite(bytes);
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al generar informe forense: " + ex.Message);
            }
        }

        protected void btnFiltrarBio_Click(object sender, EventArgs e)
        {
            TabActual = TAB_BIOMETRIA;
            MostrarTab(TabActual);
            CargarAuditoriaBiometrica();
        }

        protected void btnLimpiarBio_Click(object sender, EventArgs e)
        {
            txtFechaInicioBio.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
            txtFechaFinBio.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ddlResultadoBio.SelectedValue = "TODOS";
            txtFiltroDocBio.Text = "";

            TabActual = TAB_BIOMETRIA;
            MostrarTab(TabActual);
            CargarAuditoriaBiometrica();
        }

        protected void gvAuditoriaBiometrica_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAuditoriaBiometrica.PageIndex = e.NewPageIndex;
            TabActual = TAB_BIOMETRIA;
            MostrarTab(TabActual);
            CargarAuditoriaBiometrica();
        }

        protected string FormatearBadgeResultado(string resultado, bool vidaSuperada)
        {
            switch (resultado)
            {
                case "EXITOSO":
                    return "<span class='badge' style='background: rgba(0, 255, 200, 0.15); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.3);'><i class='fa-solid fa-shield-check me-1'></i> AUTORIZADO</span>";
                case "SPOOFING_RECHAZADO":
                    return "<span class='badge' style='background: rgba(255, 77, 77, 0.25); color: #ff4d4d; border: 1px solid rgba(255, 77, 77, 0.5); font-weight: 700;'><i class='fa-solid fa-shield-slash me-1'></i> SUPLANTACIÓN BLOQUEADA</span>";
                case "NO_COINCIDE":
                    return "<span class='badge' style='background: rgba(255, 215, 0, 0.15); color: #ffd700; border: 1px solid rgba(255, 215, 0, 0.3);'><i class='fa-solid fa-triangle-exclamation me-1'></i> NO COINCIDE</span>";
                case "CALIDAD_INSUFICIENTE":
                    return "<span class='badge' style='background: rgba(148, 163, 184, 0.15); color: #94a3b8; border: 1px solid rgba(148, 163, 184, 0.3);'><i class='fa-solid fa-video-slash me-1'></i> CALIDAD BAJA</span>";
                default:
                    return "<span class='badge bg-secondary'>" + resultado + "</span>";
            }
        }

        // ============================================
        // EVENTOS DE FILTROS
        // ============================================
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFechaInicio.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
            txtFechaFin.Text = DateTime.Now.ToString("yyyy-MM-dd");
            ddlTipoAcceso.SelectedIndex = 0;
            CargarReportes();
        }

        protected void btnFiltrarPersonal_Click(object sender, EventArgs e)
        {
            CargarPersonalRegistrado();
        }

        protected void btnLimpiarFiltroPersonal_Click(object sender, EventArgs e)
        {
            txtFiltroPersonal.Text = "";
            CargarPersonalRegistrado();
        }

        protected void btnFiltrarVehiculos_Click(object sender, EventArgs e)
        {
            CargarVehiculosRegistrados();
        }

        protected void btnLimpiarFiltroVehiculos_Click(object sender, EventArgs e)
        {
            txtFiltroVehiculo.Text = "";
            CargarVehiculosRegistrados();
        }

        // ============================================
        // EVENTOS DE PAGINACIÓN
        // ============================================
        protected void gvAccesos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAccesos.PageIndex = e.NewPageIndex;
            CargarReportes();
        }

        protected void gvPersonal_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPersonal.PageIndex = e.NewPageIndex;
            CargarPersonalRegistrado();
        }

        protected void gvVehiculos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvVehiculos.PageIndex = e.NewPageIndex;
            CargarVehiculosRegistrados();
        }

        // ============================================
        // EXPORTAR A EXCEL
        // ============================================
        protected void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicio.Text);

                if (!string.IsNullOrEmpty(txtFechaFin.Text))
                    fechaFin = DateTime.Parse(txtFechaFin.Text).AddDays(1).AddSeconds(-1);

                string tipoAcceso = ddlTipoAcceso.SelectedValue;

                DataTable dt = reportesL.ObtenerDatosExportar(fechaInicio, fechaFin, tipoAcceso);

                if (dt.Rows.Count == 0)
                {
                    string script = "Swal.fire({ icon: 'warning', title: 'Sin datos', text: 'No hay registros para exportar.', background: '#0a0e17', color: '#ffffff', confirmButtonColor: '#00ffc8' });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SinDatos", script, true);
                    return;
                }

                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Reporte de Accesos");

                    // Título
                    ws.Cell(1, 1).Value = "REPORTE DE ACCESOS - BATALLÓN DE DRONES";
                    ws.Cell(1, 1).Style.Font.Bold = true;
                    ws.Cell(1, 1).Style.Font.FontSize = 16;
                    ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(1, 1, 1, dt.Columns.Count).Merge();

                    // Fecha del reporte
                    ws.Cell(2, 1).Value = $"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    ws.Cell(2, 1).Style.Font.Italic = true;
                    ws.Range(2, 1, 2, dt.Columns.Count).Merge();

                    // Filtros aplicados
                    ws.Cell(3, 1).Value = $"Período: {(fechaInicio?.ToString("dd/MM/yyyy") ?? "Inicio")} - {(fechaFin?.ToString("dd/MM/yyyy") ?? "Fin")}";
                    ws.Cell(3, 1).Style.Font.Italic = true;
                    ws.Range(3, 1, 3, dt.Columns.Count).Merge();

                    // Resumen de estadísticas
                    var estadisticas = reportesL.ObtenerEstadisticas(fechaInicio, fechaFin);
                    ws.Cell(4, 1).Value = $"Total Accesos: {estadisticas.TotalAccesos} | Entradas: {estadisticas.Entradas} | Salidas: {estadisticas.Salidas} | Personal Único: {estadisticas.PersonalUnico}";
                    ws.Range(4, 1, 4, dt.Columns.Count).Merge();

                    int startRow = 6;

                    // Cabeceras
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var cell = ws.Cell(startRow, i + 1);
                        cell.Value = dt.Columns[i].ColumnName;
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 58, 64);
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    }

                    // Datos
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            var cell = ws.Cell(startRow + 1 + i, j + 1);
                            cell.Value = dt.Rows[i][j]?.ToString() ?? "";

                            if (j == 3)
                            {
                                string valor = dt.Rows[i][j]?.ToString() ?? "";
                                if (valor.ToUpper() == "ENTRADA")
                                {
                                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(0, 255, 200, 30);
                                }
                                else if (valor.ToUpper() == "SALIDA")
                                {
                                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 107, 107, 30);
                                }
                            }
                        }
                    }

                    ws.Columns().AdjustToContents();

                    var lastRow = startRow + dt.Rows.Count;
                    ws.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                    ws.PageSetup.Margins.Left = 0.5;
                    ws.PageSetup.Margins.Right = 0.5;
                    ws.PageSetup.Margins.Top = 0.5;
                    ws.PageSetup.Margins.Bottom = 0.5;

                    if (dt.Rows.Count > 0)
                    {
                        var tableRange = ws.Range(startRow, 1, lastRow, dt.Columns.Count);
                        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Medium;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        byte[] bytes = stream.ToArray();

                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("Content-Disposition", $"attachment; filename=Reporte_Accesos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                        Response.BinaryWrite(bytes);
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al exportar a Excel: " + ex.Message);
            }
        }

        // ============================================
        // EXPORTAR A PDF
        // ============================================
        protected void btnExportarPDF_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;

                if (!string.IsNullOrEmpty(txtFechaInicio.Text))
                    fechaInicio = DateTime.Parse(txtFechaInicio.Text);

                if (!string.IsNullOrEmpty(txtFechaFin.Text))
                    fechaFin = DateTime.Parse(txtFechaFin.Text).AddDays(1).AddSeconds(-1);

                string tipoAcceso = ddlTipoAcceso.SelectedValue;

                DataTable dt = reportesL.ObtenerDatosExportar(fechaInicio, fechaFin, tipoAcceso);

                if (dt.Rows.Count == 0)
                {
                    string script = "Swal.fire({ icon: 'warning', title: 'Sin datos', text: 'No hay registros para exportar.', background: '#0a0e17', color: '#ffffff', confirmButtonColor: '#00ffc8' });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SinDatosPDF", script, true);
                    return;
                }

                using (var ms = new MemoryStream())
                {
                    using (var pdfDoc = new iTextSharp.text.Document(
                        iTextSharp.text.PageSize.LETTER.Rotate(),
                        20, 20, 30, 30))
                    {
                        using (var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, ms))
                        {
                            pdfDoc.Open();

                            var titulo = new iTextSharp.text.Paragraph("REPORTE DE ACCESOS - BATALLÓN DE DRONES",
                                iTextSharp.text.FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD));
                            titulo.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                            pdfDoc.Add(titulo);

                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            var fechaGen = new iTextSharp.text.Paragraph($"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}",
                                iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.ITALIC));
                            fechaGen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pdfDoc.Add(fechaGen);

                            var filtros = new iTextSharp.text.Paragraph($"Período: {(fechaInicio?.ToString("dd/MM/yyyy") ?? "Inicio")} - {(fechaFin?.ToString("dd/MM/yyyy") ?? "Fin")}",
                                iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.ITALIC));
                            filtros.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pdfDoc.Add(filtros);

                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            var estadisticas = reportesL.ObtenerEstadisticas(fechaInicio, fechaFin);
                            var stats = new iTextSharp.text.Paragraph(
                                $"Total Accesos: {estadisticas.TotalAccesos} | " +
                                $"Entradas: {estadisticas.Entradas} | " +
                                $"Salidas: {estadisticas.Salidas} | " +
                                $"Personal Único: {estadisticas.PersonalUnico}",
                                iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD));
                            stats.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pdfDoc.Add(stats);

                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                            var table = new iTextSharp.text.pdf.PdfPTable(dt.Columns.Count);
                            table.WidthPercentage = 100;

                            foreach (DataColumn col in dt.Columns)
                            {
                                var cell = new iTextSharp.text.pdf.PdfPCell(
                                    new iTextSharp.text.Phrase(col.ColumnName,
                                        iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(52, 58, 64);
                                cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                cell.Padding = 5;
                                table.AddCell(cell);
                            }

                            foreach (DataRow row in dt.Rows)
                            {
                                for (int i = 0; i < dt.Columns.Count; i++)
                                {
                                    string valor = row[i]?.ToString() ?? "";

                                    var cell = new iTextSharp.text.pdf.PdfPCell(
                                        new iTextSharp.text.Phrase(valor,
                                            iTextSharp.text.FontFactory.GetFont("Arial", 9)));

                                    if (i == 3)
                                    {
                                        if (valor.ToUpper() == "ENTRADA")
                                        {
                                            cell.BackgroundColor = new iTextSharp.text.BaseColor(0, 200, 150, 50);
                                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                        }
                                        else if (valor.ToUpper() == "SALIDA")
                                        {
                                            cell.BackgroundColor = new iTextSharp.text.BaseColor(255, 100, 100, 50);
                                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                                        }
                                    }

                                    cell.Padding = 5;
                                    table.AddCell(cell);
                                }
                            }

                            pdfDoc.Add(table);

                            pdfDoc.Add(new iTextSharp.text.Paragraph(" "));
                            var footer = new iTextSharp.text.Paragraph(
                                $"Reporte generado por el Sistema Batallón de Drones - {DateTime.Now.Year}",
                                iTextSharp.text.FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.ITALIC));
                            footer.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                            pdfDoc.Add(footer);

                            pdfDoc.Close();
                        }
                    }

                    byte[] pdfBytes = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", $"attachment; filename=Reporte_Accesos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
                    Response.BinaryWrite(pdfBytes);
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al exportar a PDF: " + ex.Message);
            }
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            string script = "window.print();";
            ScriptManager.RegisterStartupScript(this, GetType(), "Imprimir", script, true);
        }

        private void MostrarAlerta(string icono, string titulo, string mensaje)
        {
            string script = $"Swal.fire({{ icon: '{HttpUtility.JavaScriptStringEncode(icono)}', title: '{HttpUtility.JavaScriptStringEncode(titulo)}', text: '{HttpUtility.JavaScriptStringEncode(mensaje)}', background: '#0a0e17', color: '#ffffff', confirmButtonColor: '#00ffc8' }});";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }
    }
}