using System;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Linq;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using ProyectoIndividual.Datos;
using System.Collections.Generic;

namespace ProyectoIndividual.Vista.Monitoreo
{
    public partial class ControlAcceso : System.Web.UI.Page
    {
        private readonly ControlAccesoL controlAccesoL = new ControlAccesoL();
        private readonly RegistroSesionesL registroSesionesL = new RegistroSesionesL();
        private readonly ReconocimientoFacialL reconocimientoFacialL = new ReconocimientoFacialL();
        private readonly AuditoriaBiometricaL auditoriaBiometricaL = new AuditoriaBiometricaL();

        protected void Page_Load(object sender, EventArgs e)
        {
            ReconocimientoFacialD.CargarDependenciasNativas();
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            if (!IsPostBack)
            {
                InicializarPaneles();
                VerificarEstadoModeloFacial();
                CargarOficialesAutorizantes();
            }
        }

        private void InicializarPaneles()
        {
            panelResultado.Visible = false;
            pnlSinDatos.Visible = true;
            pnlBiometrico.Visible = true;
            pnlDetallesValidacion.Visible = false;
            pnlPaso2Visitante.Visible = false;
            badgeClasificacion.Visible = false;
            pnlAlertaForense.Visible = false;

            lblEstado.Text = "Esperando captura facial o ingreso de documento...";
            lblEstado.CssClass = "status-display waiting text-center d-block";

            txtDocumento.Text = "";
            hfImagenBase64.Value = "";

            ActualizarBadgeEstado("statusPersonal", "Consola en Espera", "waiting");
            ActualizarBadgeEstado("statusResultado", "Pendiente", "waiting");
        }

        private void CargarOficialesAutorizantes()
        {
            try
            {
                ddlOficialAutoriza.Items.Clear();
                ddlOficialAutoriza.Items.Add(new System.Web.UI.WebControls.ListItem("-- Seleccione Oficial Receptor --", "0"));

                List<Personal> oficiales = controlAccesoL.ListarOficialesParaAutorizar();
                foreach (Personal ofi in oficiales)
                {
                    string rango = ofi.Rango?.Nombre ?? "Oficial";
                    string unidad = ofi.Unidad?.Nombre ?? "Batallón";
                    string texto = $"{rango} - {ofi.NombreCompleto} ({unidad})";
                    ddlOficialAutoriza.Items.Add(new System.Web.UI.WebControls.ListItem(texto, ofi.Id.ToString()));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar lista de oficiales: " + ex.Message);
            }
        }

        private void ActualizarBadgeEstado(string id, string texto, string tipo)
        {
            var badge = FindControl(id) as System.Web.UI.HtmlControls.HtmlGenericControl;
            if (badge != null)
            {
                badge.InnerHtml = $"<i class='bi bi-record-circle me-1'></i> {texto}";
                badge.Attributes["class"] = $"panel-status {tipo}";
            }
        }

        private void VerificarEstadoModeloFacial()
        {
            try
            {
                bool modeloExiste = reconocimientoFacialL.ModeloEntrenado();
                int totalFotos = reconocimientoFacialL.ObtenerImagenes().Count;

                string mensajeEstado = modeloExiste ?
                    $"Biometría lista ({totalFotos} capturas registradas)" :
                    "Sin entrenamiento. Use 'Sincronizar Fotos' para calibrar.";

                lblEstadoEntrenamiento.Text = mensajeEstado;

                string script = $@"console.log('🔍 Estado del modelo facial: {mensajeEstado}');";
                ScriptManager.RegisterStartupScript(this, GetType(), "EstadoModelo", script, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al verificar modelo: {ex.Message}");
            }
        }

        // ============================================
        // NAVEGACIÓN Y SELECCIÓN DE MÉTODOS DE VALIDACIÓN
        // ============================================

        protected void btnValidarDocumento_Click(object sender, EventArgs e)
        {
            try
            {
                pnlBiometrico.Visible = false;

                string script = @"
                    if (typeof detenerCamara === 'function') { detenerCamara(); }
                    var pnlBio = document.getElementById('pnlBiometrico');
                    if (pnlBio) { pnlBio.style.display = 'none'; }
                    var txtDoc = document.getElementById('" + txtDocumento.ClientID + @"');
                    if (txtDoc) { txtDoc.focus(); }
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "ActivarModoDocumento", script, true);

                if (!string.IsNullOrWhiteSpace(txtDocumento.Text))
                {
                    ProcesarAcceso(txtDocumento.Text.Trim(), "DOCUMENTO");
                }
                else
                {
                    UpdatePanelPrincipal.Update();
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error al cambiar a modo documento: " + ex.Message, "danger");
            }
        }

        protected void btnReconocimientoFacial_Click(object sender, EventArgs e)
        {
            try
            {
                pnlBiometrico.Visible = true;
                pnlSinDatos.Visible = false;
                panelResultado.Visible = false;
                pnlDetallesValidacion.Visible = false;
                pnlPaso2Visitante.Visible = false;

                UpdatePanelPrincipal.Update();

                ActualizarEstado("Sensor biométrico activo. Presione 'Iniciar' y luego 'Capturar y Escanear Rostro'.", "info");

                string script = @"
                    setTimeout(function() { 
                        var pnlBio = document.getElementById('pnlBiometrico');
                        if (pnlBio) {
                            pnlBio.style.display = 'block';
                            pnlBio.style.visibility = 'visible';
                        }
                        if (typeof iniciarCamara === 'function') {
                            iniciarCamara(); 
                        }
                    }, 300);
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "IniciarCamaraFacial", script, true);

                RegistrarEventoAuditoria("CONTROL_ACCESO", "INICIO_RECONOCIMIENTO_FACIAL", "Activación de sensor biométrico WebRTC");
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error al iniciar reconocimiento facial: " + ex.Message, "danger");
            }
        }

        protected void btnHuella_Click(object sender, EventArgs e)
        {
            try
            {
                pnlBiometrico.Visible = false;

                string documento = txtDocumento.Text.Trim();
                if (string.IsNullOrEmpty(documento))
                {
                    documento = ViewState["DocumentoActual"]?.ToString();
                }

                if (string.IsNullOrEmpty(documento))
                {
                    MostrarMensajeError("Ingrese primero un número de cédula o documento para la lectura dactiloscópica.", "warning");
                    txtDocumento.Focus();
                    return;
                }

                ProcesarAcceso(documento, "HUELLA_DIGITAL");
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error en validación de huella: " + ex.Message, "danger");
            }
        }

        // ============================================
        // VALIDACIÓN POR DOCUMENTO (BOTÓN BUSCAR)
        // ============================================
        protected void btnBuscarDocumento_Click(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();
            ProcesarAcceso(documento, "DOCUMENTO");
        }

        // ============================================
        // VALIDACIÓN FACIAL DESDE EL PANEL BIOMÉTRICO EN VIVO (CON PRUEBA DE VIDA Y AUDITORÍA FORENSE)
        // ============================================
        protected void btnValidarFacial_Click(object sender, EventArgs e)
        {
            try
            {
                string imagenBase64 = hfImagenBase64.Value;
                string imagenBase64Segunda = hfImagenBase64Segunda?.Value;

                if (string.IsNullOrEmpty(imagenBase64))
                {
                    MostrarMensajeError("Primero debe capturar una imagen del rostro utilizando la cámara.", "warning");
                    return;
                }

                // Preservar la captura facial en la miniatura de la interfaz
                imgCaptura.ImageUrl = imagenBase64;

                string base64Data1 = imagenBase64.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "");
                byte[] imagenBytes1 = Convert.FromBase64String(base64Data1);

                byte[] imagenBytes2 = null;
                if (!string.IsNullOrEmpty(imagenBase64Segunda))
                {
                    string base64Data2 = imagenBase64Segunda.Replace("data:image/png;base64,", "").Replace("data:image/jpeg;base64,", "");
                    imagenBytes2 = Convert.FromBase64String(base64Data2);
                }

                if (!reconocimientoFacialL.ModeloEntrenado())
                {
                    var sincAuto = reconocimientoFacialL.SincronizarYEntrenarConFotosPersonal();
                    if (!sincAuto.Exitoso)
                    {
                        MostrarMensajeError("❌ Base de datos biométrica sin fotos registradas. Registre personal con foto o sincronice la base.", "warning");
                        return;
                    }
                }

                // Identificar operador de guardia e IP de la terminal
                string email = Session["Email"]?.ToString();
                int idUsuarioOperador = !string.IsNullOrEmpty(email) ? registroSesionesL.ObtenerIdUsuarioPorEmail(email) : 1;
                string ipTerminal = Request.UserHostAddress;

                // Reconocimiento facial en vivo con evaluación de prueba de vida anti-spoofing
                ValidacionBiometrica resultado;
                if (imagenBytes2 != null && imagenBytes2.Length > 0)
                {
                    resultado = reconocimientoFacialL.ReconocerRostroEnVivoConPruebaVida(imagenBytes1, imagenBytes2);
                }
                else
                {
                    resultado = reconocimientoFacialL.ReconocerRostroEnVivo(imagenBytes1);
                }

                // 1. Verificación Anti-Spoofing: Si no superó la prueba de vida (foto impresa, pantalla o video estático)
                if (!resultado.PruebaDeVidaSuperada)
                {
                    int idEvidencia = auditoriaBiometricaL.RegistrarEventoForense(
                        idUsuarioOperador, null, imagenBytes1, resultado, ipTerminal, "Intento de suplantación detectado en sensor biométrico");

                    string soundDeny = "if (typeof sonarTactico === 'function') { sonarTactico('denied'); }";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SonarDenegadoFacial", soundDeny, true);

                    ActivarAlertaForense(
                        "DEFCON 1: INTENTO DE SUPLANTACIÓN BIOMÉTRICA",
                        $"{resultado.DetallePruebaVida} (Índice biológico: {resultado.IndiceVida:F2}%)",
                        $"EVIDENCIA #{idEvidencia:D5}");

                    MostrarAlertaTacticoMilitar(
                        "ALERTA DE SEGURIDAD BIOMÉTRICA",
                        $"<strong>Intento de suplantación bloqueado.</strong><br>{resultado.DetallePruebaVida}<br><br><small class='text-muted'>Cadena de custodia activada. Evidencia fotográfica archivada como <strong>#{idEvidencia:D5}</strong>.</small>",
                        "error");
                    return;
                }

                // 2. Verificación de Coincidencia de Identidad LBPH
                if (resultado.Exitoso && resultado.Coincide && !string.IsNullOrEmpty(resultado.Documento))
                {
                    int idEvidencia = auditoriaBiometricaL.RegistrarEventoForense(
                        idUsuarioOperador, resultado.Documento, imagenBytes1, resultado, ipTerminal, "Acceso facial autorizado");

                    pnlAlertaForense.Visible = false;

                    string soundScript = "if (typeof sonarTactico === 'function') { sonarTactico('ok'); }";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SonarExitoFacial", soundScript, true);

                    ProcesarAcceso(resultado.Documento, "RECONOCIMIENTO_FACIAL", resultado.Confianza);
                }
                else
                {
                    string motivo = !string.IsNullOrEmpty(resultado.Mensaje) ? resultado.Mensaje : "Rostro no identificado en el censo militar";
                    int idEvidencia = auditoriaBiometricaL.RegistrarEventoForense(
                        idUsuarioOperador, null, imagenBytes1, resultado, ipTerminal, motivo);

                    string soundDeny = "if (typeof sonarTactico === 'function') { sonarTactico('denied'); }";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SonarNoCoincideFacial", soundDeny, true);

                    string extraRostros = resultado.AdvertenciaMultiplesRostros ? $" [Alerta: {resultado.RostrosDetectados} rostros simultáneos]" : "";
                    ActivarAlertaForense(
                        "ROSTRO NO AUTORIZADO",
                        $"{motivo}{extraRostros} (Distancia Chi2: {resultado.Distancia:F1})",
                        $"REGISTRO #{idEvidencia:D5}");

                    MostrarMensajeError($"❌ Reconocimiento facial: {motivo}. Puede ingresar la cédula manualmente para verificar o autorizar ingreso de visitante (Evidencia #{idEvidencia:D5}).", "warning");
                }
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error en validación facial biométrica: " + ex.Message, "danger");
            }
        }

        // ============================================
        // SINCRONIZACIÓN Y ENTRENAMIENTO BIOMÉTRICO
        // ============================================
        protected void btnSincronizarFotos_Click(object sender, EventArgs e)
        {
            try
            {
                ReconocimientoFacialD.CargarDependenciasNativas();
                var res = reconocimientoFacialL.SincronizarYEntrenarConFotosPersonal();
                lblEstadoEntrenamiento.Text = res.Exitoso ? $"Sincronizado: {res.Mensaje}" : "Error de sincronización";

                string icon = res.Exitoso ? "success" : "error";
                string titulo = res.Exitoso ? "Base Biométrica Actualizada" : "Atención";
                string safeMsg = HttpUtility.JavaScriptStringEncode(res.Mensaje ?? "");

                string script = $@"
                    Swal.fire({{
                        icon: '{icon}',
                        title: '{titulo}',
                        text: '{safeMsg}',
                        confirmButtonColor: '#00ffc8',
                        background: '#0a0e17',
                        color: '#ffffff'
                    }});
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "SincronizacionFotos", script, true);

                VerificarEstadoModeloFacial();
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error al sincronizar fotos del personal: " + ex.Message, "danger");
            }
        }

        protected void btnEntrenarModelo_Click(object sender, EventArgs e)
        {
            try
            {
                var resultado = reconocimientoFacialL.InicializarModeloConFotosExistentes();

                string safeMensaje = HttpUtility.JavaScriptStringEncode(resultado.Mensaje ?? "");
                string script = $@"
                    Swal.fire({{
                        icon: '{(resultado.Exitoso ? "success" : "error")}',
                        title: '{(resultado.Exitoso ? "✅ Modelo Entrenado" : "❌ Error")}',
                        text: '{safeMensaje}',
                        confirmButtonColor: '#00ffc8',
                        background: '#0a0e17',
                        color: '#ffffff'
                    }});
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "ResultadoEntrenamiento", script, true);

                VerificarEstadoModeloFacial();

                RegistrarEventoAuditoria("CONTROL_ACCESO", "ENTRENAMIENTO_MODELO",
                    resultado.Exitoso ? "Modelo facial entrenado correctamente" : "Error al entrenar modelo: " + (resultado.Mensaje ?? ""));
            }
            catch (Exception ex)
            {
                string safeError = HttpUtility.JavaScriptStringEncode(ex.Message ?? "");
                string script = $@"
                    Swal.fire({{
                        icon: 'error',
                        title: 'Error',
                        text: 'Error al entrenar el modelo: {safeError}',
                        confirmButtonColor: '#00ffc8',
                        background: '#0a0e17',
                        color: '#ffffff'
                    }});
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "ErrorEntrenamiento", script, true);
            }
        }

        // ============================================
        // MOTOR DE PROCESAMIENTO CENTRAL DE ACCESOS
        // (DISTINCIÓN PERSONAL INTERNO vs VISITANTES EN 2 PASOS)
        // ============================================
        private void ProcesarAcceso(string documento, string metodoValidacion, double? confianza = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(documento))
                {
                    MostrarMensajeError("Por favor, ingrese un número de documento.", "warning");
                    txtDocumento.Focus();
                    return;
                }

                string docLimpio = documento.Trim();
                ViewState["DocumentoActual"] = docLimpio;

                int idOperador = 1;
                if (Session["IdUsuario"] != null && int.TryParse(Session["IdUsuario"].ToString(), out int idSes))
                {
                    idOperador = idSes;
                }

                // Invocar motor lógico con distinción de tipo de personal y estados
                ResultadoAccesoPersonal res = controlAccesoL.ProcesarAccesoPersonalConEstados(docLimpio, 1, idOperador);
                bool mantenerBiometrico = pnlBiometrico.Visible;

                // CASO 1: NO EXISTE EN BASE DE DATOS DE PERSONAL
                // Se permite a la guardia registrar su ingreso como Visitante Temporal no registrado (Paso 2)
                if (!res.ExisteEnBaseDatos)
                {
                    panelResultado.Visible = false;
                    pnlSinDatos.Visible = false;
                    pnlDetallesValidacion.Visible = true;
                    pnlBiometrico.Visible = mantenerBiometrico;

                    // Abrir protocolo Paso 2 para Visitante Temporal
                    pnlPaso2Visitante.Visible = true;
                    txtVisitanteCedula.Text = docLimpio;
                    txtVisitanteNombre.Text = "";
                    txtNumeroGafete.Text = "";

                    badgeClasificacion.Visible = true;
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-visitor";
                    litTextoClasificacion.Text = "VISITANTE EXTERNO (NO REGISTRADO PREVIAMENTE)";

                    lblEstado.Text = "⚠️ VISITANTE DETECTADO: REQUIERE AUTORIZACIÓN (PASO 2)";
                    lblEstado.CssClass = "status-display waiting text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Visitante Externo", "waiting");
                    ActualizarBadgeEstado("statusResultado", "Paso 2 Requerido", "waiting");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-warning mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-shield-exclamation me-2";
                    lblMensajeValidacion.Text = $"<strong>SUJETO EXTERNO NO CENSADO:</strong> El documento <code>{HttpUtility.HtmlEncode(docLimpio)}</code> no figura en el censo de personal permanente. Si es una visita oficial autorizada, complete a continuación el <strong>Paso 2: Protocolo de Autorización</strong>.";

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "VISITANTE_NO_REGISTRADO_DETECTADO",
                        $"Documento {docLimpio} no censado vía {metodoValidacion}. Requiere Paso 2.");

                    ForzarVisibilidadPaneles();
                    UpdatePanelPrincipal.Update();
                    return;
                }

                // CASO 2: EXISTE PERO ESTÁ INACTIVO
                if (!res.EsActivo)
                {
                    CargarDatosPersonal(res.Persona, res);
                    panelResultado.Visible = true;
                    pnlSinDatos.Visible = false;
                    pnlDetallesValidacion.Visible = true;
                    pnlBiometrico.Visible = mantenerBiometrico;
                    pnlPaso2Visitante.Visible = false;

                    badgeClasificacion.Visible = true;
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-visitor";
                    litTextoClasificacion.Text = "PERSONAL INACTIVO / DADO DE BAJA";

                    lblEstado.Text = "⛔ PERSONAL INACTIVO / RESTRINGIDO";
                    lblEstado.CssClass = "status-display error text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Personal Inactivo", "inactive");
                    ActualizarBadgeEstado("statusResultado", "Acceso Denegado", "inactive");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-error mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-slash-circle-fill me-2";
                    lblMensajeValidacion.Text = $"<strong>ACCESO DENEGADO:</strong> El personal <strong>{HttpUtility.HtmlEncode(res.Persona.NombreCompleto)}</strong> figura en estado <strong>INACTIVO / DADO DE BAJA</strong> en la unidad militar. Notifique al Oficial de Guardia.";

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "ACCESO_DENEGADO_INACTIVO",
                        $"Intento de acceso de personal inactivo: {res.Persona.NombreCompleto} (Doc: {docLimpio})");

                    ForzarVisibilidadPaneles();
                    UpdatePanelPrincipal.Update();
                    return;
                }

                // CASO 3: VISITANTE REGISTRADO QUE VA A INGRESAR -> REQUIERE PASO 2
                if (!res.EsInterno && res.RequierePaso2)
                {
                    CargarDatosPersonal(res.Persona, res);
                    panelResultado.Visible = true;
                    pnlSinDatos.Visible = false;
                    pnlDetallesValidacion.Visible = true;
                    pnlBiometrico.Visible = mantenerBiometrico;
                    pnlPaso2Visitante.Visible = true;

                    txtVisitanteCedula.Text = res.Persona.CedulaCivil ?? res.Persona.CedulaMilitar ?? docLimpio;
                    txtVisitanteNombre.Text = res.Persona.NombreCompleto;

                    badgeClasificacion.Visible = true;
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-visitor";
                    litTextoClasificacion.Text = "VISITANTE EXTERNO REGISTRADO";

                    lblEstado.Text = "🛡️ VISITANTE EXTERNO: VERIFICACIÓN EN DOS PASOS REQUERIDA";
                    lblEstado.CssClass = "status-display waiting text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Visitante en Guardia", "waiting");
                    ActualizarBadgeEstado("statusResultado", "Paso 2 Pendiente", "waiting");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-warning mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-card-checklist me-2";
                    lblMensajeValidacion.Text = $"<strong>PROTOCOLO EN DOS PASOS:</strong> <strong>{HttpUtility.HtmlEncode(res.Persona.NombreCompleto)}</strong> ha sido identificado como <strong>Visitante</strong>. Complete a continuación el <strong>Paso 2</strong> (Motivo, Área de Destino, Oficial Receptor y Número de Gafete) para asentar su entrada.";

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "VISITANTE_PASO_2_SOLICITADO",
                        $"Paso 2 solicitado para visitante registrado: {res.Persona.NombreCompleto} ({docLimpio})");

                    ForzarVisibilidadPaneles();
                    UpdatePanelPrincipal.Update();
                    return;
                }

                // CASO 4: PERSONAL INTERNO O SALIDA DE VISITANTE DIRECTA
                CargarDatosPersonal(res.Persona, res);
                panelResultado.Visible = true;
                pnlSinDatos.Visible = false;
                pnlDetallesValidacion.Visible = true;
                pnlBiometrico.Visible = mantenerBiometrico;
                pnlPaso2Visitante.Visible = false;

                badgeClasificacion.Visible = true;
                if (res.EsInterno)
                {
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-internal";
                    litTextoClasificacion.Text = "PERSONAL INTERNO REGISTRADO";
                }
                else
                {
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-visitor";
                    litTextoClasificacion.Text = "VISITANTE EXTERNO (EGRESO)";
                }

                string detalleBio = (confianza.HasValue && confianza.Value > 0)
                    ? $" &bull; <span class='text-info'><i class='bi bi-fingerprint'></i> Biometría Facial: {confianza.Value:P1}</span>"
                    : "";

                if (res.NuevoMovimiento == "ENTRADA")
                {
                    lblEstado.Text = "✅ ACCESO AUTORIZADO - INGRESO";
                    lblEstado.CssClass = "status-display success text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Personal en Base [DENTRO]", "active");
                    ActualizarBadgeEstado("statusResultado", "Entrada Concedida", "active");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-success mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-check-circle-fill me-2";
                    lblMensajeValidacion.Text = $"<strong>ENTRADA AUTORIZADA:</strong> Bienvenido/a a la instalación militar, <strong>{HttpUtility.HtmlEncode(res.Persona.NombreCompleto)}</strong>. Estado de presencia actualizado a <strong>DENTRO</strong>. Registro: {res.FechaRegistroActual:HH:mm:ss}{detalleBio}.";

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "ENTRADA_REGISTRADA",
                        $"Entrada registrada para {res.Persona.NombreCompleto} ({docLimpio}) vía {metodoValidacion}. Estado: DENTRO");
                }
                else
                {
                    lblEstado.Text = "✅ SALIDA REGISTRADA - EGRESO";
                    lblEstado.CssClass = "status-display success text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Personal Fuera [FUERA]", "waiting");
                    ActualizarBadgeEstado("statusResultado", "Salida Registrada", "active");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-success mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-box-arrow-right me-2";

                    string recordatorioGafete = (!res.EsInterno) ? " <strong style='color: #ffd700;'>[RECUERDE SOLICITAR LA DEVOLUCIÓN DEL GAFETE DE VISITANTE]</strong>" : "";

                    lblMensajeValidacion.Text = $"<strong>SALIDA REGISTRADA:</strong> El personal <strong>{HttpUtility.HtmlEncode(res.Persona.NombreCompleto)}</strong> se retira de la instalación. Estado de presencia actualizado a <strong>FUERA</strong>. <strong>Tiempo de permanencia:</strong> {HttpUtility.HtmlEncode(res.TiempoPermanenciaTexto)}.{recordatorioGafete}{detalleBio}";

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "SALIDA_REGISTRADA",
                        $"Salida registrada para {res.Persona.NombreCompleto} ({docLimpio}) vía {metodoValidacion}. Permanencia: {res.TiempoPermanenciaTexto}. Estado: FUERA");
                }

                string confTexto = (confianza.HasValue && confianza.Value > 0) ? $" ({confianza.Value:P0} coincidencia)" : "";
                string safeNombre = HttpUtility.JavaScriptStringEncode(res.Persona.NombreCompleto ?? docLimpio);
                string safeMov = HttpUtility.JavaScriptStringEncode(res.NuevoMovimiento ?? "ACCESO");
                string toastScript = $@"
                    if (typeof Swal !== 'undefined') {{
                        Swal.fire({{
                            icon: 'success',
                            title: '✅ {safeMov} AUTORIZADA',
                            html: '<strong>{safeNombre}</strong><br/><span style=""color:#00ffc8;font-size:0.9rem;"">Documento: {HttpUtility.JavaScriptStringEncode(docLimpio)}{confTexto}</span>',
                            timer: 2800,
                            timerProgressBar: true,
                            showConfirmButton: false,
                            background: '#0a0e17',
                            color: '#ffffff'
                        }});
                    }}
                ";
                ScriptManager.RegisterStartupScript(this, GetType(), "ConfirmacionAccesoExito", toastScript, true);

                ForzarVisibilidadPaneles();
                UpdatePanelPrincipal.Update();
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error al procesar el acceso: " + ex.Message, "danger");
            }
        }

        // ============================================
        // EVENTOS DEL PROTOCOLO PASO 2: VISITANTE
        // ============================================
        protected void btnConfirmarPaso2Visitante_Click(object sender, EventArgs e)
        {
            try
            {
                string cedula = txtVisitanteCedula.Text.Trim();
                string nombre = txtVisitanteNombre.Text.Trim();
                string motivo = ddlMotivoVisita.SelectedValue;
                string area = ddlAreaDestino.SelectedValue;
                int idOficial = int.TryParse(ddlOficialAutoriza.SelectedValue, out int ofId) ? ofId : 0;
                string gafete = txtNumeroGafete.Text.Trim();

                if (string.IsNullOrWhiteSpace(cedula))
                {
                    MostrarMensajeError("Cédula de visitante no válida.", "warning");
                    return;
                }

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MostrarMensajeError("Ingrese los nombres y apellidos completos del visitante.", "warning");
                    txtVisitanteNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(gafete))
                {
                    MostrarMensajeError("Por directiva militar de seguridad, asigne el número del gafete entregado.", "warning");
                    txtNumeroGafete.Focus();
                    return;
                }

                int idOperador = 1;
                if (Session["IdUsuario"] != null && int.TryParse(Session["IdUsuario"].ToString(), out int idSes))
                {
                    idOperador = idSes;
                }

                string oficialNombre = (ddlOficialAutoriza.SelectedItem != null && ddlOficialAutoriza.SelectedValue != "0")
                    ? ddlOficialAutoriza.SelectedItem.Text
                    : "Oficial de Guardia";

                ResultadoAccesoPersonal res;
                Personal pExistente = controlAccesoL.ObtenerPersonalPorDocumento(cedula);
                if (pExistente != null)
                {
                    res = controlAccesoL.ProcesarAccesoVisitantePaso2(pExistente.Id, motivo, area, oficialNombre, gafete, 1, idOperador);
                }
                else
                {
                    res = controlAccesoL.ProcesarAccesoVisitanteNoRegistradoPaso2(cedula, nombre, motivo, area, oficialNombre, gafete, 1, idOperador);
                }

                if (res != null && res.Permitido)
                {
                    pnlPaso2Visitante.Visible = false;
                    CargarDatosPersonal(res.Persona, res);
                    panelResultado.Visible = true;
                    pnlSinDatos.Visible = false;
                    pnlDetallesValidacion.Visible = true;

                    badgeClasificacion.Visible = true;
                    badgeClasificacion.Attributes["class"] = "badge-classification badge-classification-visitor";
                    litTextoClasificacion.Text = "VISITANTE EXTERNO AUTORIZADO";

                    lblEstado.Text = "✅ VISITANTE AUTORIZADO - INGRESO CONCEDIDO";
                    lblEstado.CssClass = "status-display success text-center d-block";

                    ActualizarBadgeEstado("statusPersonal", "Visitante en Base [DENTRO]", "active");
                    ActualizarBadgeEstado("statusResultado", "Entrada Concedida", "active");

                    divAlertValidacion.Attributes["class"] = "alert-military alert-military-success mt-3";
                    iconAlertValidacion.Attributes["class"] = "bi bi-shield-check me-2";
                    lblMensajeValidacion.Text = $"<strong>INGRESO DE VISITANTE AUTORIZADO:</strong> <strong>{HttpUtility.HtmlEncode(res.Persona.NombreCompleto)}</strong> ha ingresado a la base militar.<br/>" +
                        $"&bull; <strong>Destino:</strong> {HttpUtility.HtmlEncode(area)}<br/>" +
                        $"&bull; <strong>Motivo:</strong> {HttpUtility.HtmlEncode(motivo)}<br/>" +
                        $"&bull; <strong>Gafete Asignado:</strong> <span class='badge bg-warning text-dark'>{HttpUtility.HtmlEncode(gafete)}</span><br/>" +
                        $"&bull; <strong>Hora de Ingreso:</strong> {res.FechaRegistroActual:HH:mm:ss}.";

                    string safeMsg = HttpUtility.JavaScriptStringEncode($"Visitante {res.Persona.NombreCompleto} autorizado con éxito. Gafete asignado: {gafete}");
                    string script = $@"
                        if (typeof sonarTactico === 'function') {{ sonarTactico('ok'); }}
                        Swal.fire({{
                            icon: 'success',
                            title: 'Acceso de Visitante Concedido',
                            text: '{safeMsg}',
                            confirmButtonColor: '#00ffc8',
                            background: '#0a0e17',
                            color: '#ffffff'
                        }});
                    ";
                    ScriptManager.RegisterStartupScript(this, GetType(), "VisitanteExito", script, true);

                    RegistrarEventoAuditoria("CONTROL_ACCESO", "VISITANTE_AUTORIZADO_PASO_2",
                        $"Visitante {res.Persona.NombreCompleto} ({cedula}) autorizado. Área: {area}, Gafete: {gafete}, Oficial: {idOficial}");
                }
                else
                {
                    MostrarMensajeError("No se pudo completar el registro del visitante. Verifique los datos ingresados.", "danger");
                }

                ForzarVisibilidadPaneles();
                UpdatePanelPrincipal.Update();
            }
            catch (Exception ex)
            {
                MostrarMensajeError("Error al autorizar visitante en Paso 2: " + ex.Message, "danger");
            }
        }

        protected void btnCancelarPaso2_Click(object sender, EventArgs e)
        {
            pnlPaso2Visitante.Visible = false;
            InicializarPaneles();
            UpdatePanelPrincipal.Update();
        }

        // ============================================
        // MÉTODOS AUXILIARES DE PRESENTACIÓN
        // ============================================

        private void CargarDatosPersonal(Personal persona, ResultadoAccesoPersonal res)
        {
            try
            {
                if (persona == null) return;

                lblNombreCompleto.Text = persona.NombreCompleto;
                lblDocumento.Text = persona.CedulaCivil ?? persona.CedulaMilitar ?? "N/A";
                lblCedulaCivil.Text = persona.CedulaCivil ?? "N/A";
                lblCedulaMilitar.Text = persona.CedulaMilitar ?? "N/A";
                lblTelefono.Text = persona.Telefono ?? "N/A";
                lblUnidad.Text = persona.Unidad?.Nombre ?? "N/A";
                lblTipoPersonal.Text = persona.TipoPersonal?.Nombre ?? "N/A";
                lblRango.Text = persona.Rango?.Nombre ?? "N/A";

                // Cargar fotografía (busca en ~/imagenes, luego en la captura biométrica protegida)
                string docFoto = (persona.CedulaCivil ?? persona.CedulaMilitar ?? "").Trim();
                string dirCapturas = !string.IsNullOrEmpty(docFoto)
                    ? Path.Combine(RutaBiometrica.RutaCapturas, docFoto)
                    : null;
                if (!string.IsNullOrEmpty(persona.Foto) && File.Exists(Server.MapPath("~/imagenes/" + persona.Foto)))
                {
                    imgFoto.ImageUrl = "~/imagenes/" + persona.Foto;
                }
                else if (!string.IsNullOrEmpty(dirCapturas) && Directory.Exists(dirCapturas))
                {
                    string[] archivos = Directory.GetFiles(dirCapturas, "*.jpg")
                        .Concat(Directory.GetFiles(dirCapturas, "*.png"))
                        .OrderBy(Path.GetFileName)
                        .ToArray();
                    if (archivos.Length > 0)
                    {
                        string nombreArchivo = Path.GetFileName(archivos[0]);
                        imgFoto.ImageUrl = ResolveUrl("~/Vista/ImagenBiometrica.ashx")
                            + "?id=" + HttpUtility.UrlEncode(docFoto)
                            + "&file=" + HttpUtility.UrlEncode(nombreArchivo);
                    }
                    else if (!string.IsNullOrEmpty(hfImagenBase64.Value))
                    {
                        imgFoto.ImageUrl = hfImagenBase64.Value;
                    }
                    else
                    {
                        imgFoto.ImageUrl = "https://placehold.co/200x200/1a1a2e/00ffc8?text=Sin+Foto";
                    }
                }
                else if (!string.IsNullOrEmpty(hfImagenBase64.Value))
                {
                    imgFoto.ImageUrl = hfImagenBase64.Value;
                }
                else
                {
                    imgFoto.ImageUrl = "https://placehold.co/200x200/1a1a2e/00ffc8?text=Sin+Foto";
                }

                // Distinción visual de Estados de Presencia y Permanencia
                if (res != null && res.EstadoActualizado == "DENTRO")
                {
                    lblEstadoPresencia.Text = "<span style='background: rgba(0, 255, 200, 0.15); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.4); padding: 4px 12px; border-radius: 6px; font-weight: 700; font-size: 0.85rem;'><i class='bi bi-building-check me-1'></i> DENTRO DE LA BASE</span>";
                    lblTiempoPermanencia.Text = $"<span style='color: #a5b4fc; font-size: 0.9rem;'><i class='bi bi-clock me-1'></i> En curso (Ingresó {res.FechaRegistroActual:HH:mm:ss})</span>";
                }
                else if (res != null)
                {
                    lblEstadoPresencia.Text = "<span style='background: rgba(148, 163, 184, 0.15); color: #cbd5e1; border: 1px solid rgba(148, 163, 184, 0.3); padding: 4px 12px; border-radius: 6px; font-weight: 700; font-size: 0.85rem;'><i class='bi bi-person-walking me-1'></i> FUERA DE LA BASE</span>";
                    string tiempo = !string.IsNullOrEmpty(res.TiempoPermanenciaTexto) ? res.TiempoPermanenciaTexto : "0 min";
                    string ingresoPrevio = res.FechaUltimoMovimiento.HasValue ? $" <small style='color: rgba(255,255,255,0.4);'>({res.FechaUltimoMovimiento.Value:dd/MM/yyyy HH:mm})</small>" : "";
                    lblTiempoPermanencia.Text = $"<span style='color: #d4af37; font-weight: 600; font-size: 0.9rem;'><i class='bi bi-stopwatch me-1'></i> {tiempo}</span>{ingresoPrevio}";
                }
                else
                {
                    lblEstadoPresencia.Text = "<span style='color: rgba(255,255,255,0.5);'>---</span>";
                    lblTiempoPermanencia.Text = "<span style='color: rgba(255,255,255,0.5);'>---</span>";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar ficha de personal: " + ex.Message);
            }
        }

        private void ForzarVisibilidadPaneles()
        {
            string script = @"
                var panelResultado = document.getElementById('panelResultado');
                var pnlDetalles = document.getElementById('pnlDetallesValidacion');
                var pnlSinDatos = document.getElementById('pnlSinDatos');
                var pnlPaso2 = document.getElementById('pnlPaso2Visitante');
                
                if (panelResultado && panelResultado.style.display !== 'none') {
                    panelResultado.style.display = 'block';
                    panelResultado.style.visibility = 'visible';
                }
                if (pnlDetalles && pnlDetalles.style.display !== 'none') {
                    pnlDetalles.style.display = 'block';
                    pnlDetalles.style.visibility = 'visible';
                }
                if (pnlPaso2 && pnlPaso2.style.display !== 'none') {
                    pnlPaso2.style.display = 'block';
                    pnlPaso2.style.visibility = 'visible';
                }
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "ForzarVisibilidad", script, true);
        }

        private void MostrarMensajeError(string mensaje, string tipo = "warning")
        {
            bool mantenerCamara = pnlBiometrico.Visible;
            pnlSinDatos.Visible = false;
            panelResultado.Visible = false;
            pnlDetallesValidacion.Visible = true;
            pnlBiometrico.Visible = mantenerCamara;

            lblEstado.Text = "⚠️ " + mensaje;
            lblEstado.CssClass = GetStatusClass(tipo);

            if (tipo == "danger")
            {
                ActualizarBadgeEstado("statusResultado", "Error", "inactive");
                divAlertValidacion.Attributes["class"] = "alert-military alert-military-error mt-3";
                iconAlertValidacion.Attributes["class"] = "bi bi-triangle-fill me-2";
            }
            else
            {
                ActualizarBadgeEstado("statusResultado", "Advertencia", "waiting");
                divAlertValidacion.Attributes["class"] = "alert-military alert-military-warning mt-3";
                iconAlertValidacion.Attributes["class"] = "bi bi-info-circle me-2";
            }

            if (!string.IsNullOrEmpty(hfImagenBase64.Value))
            {
                imgCaptura.ImageUrl = hfImagenBase64.Value;
            }

            lblMensajeValidacion.Text = HttpUtility.HtmlEncode(mensaje);

            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje);
            string icon = tipo == "danger" ? "error" : "warning";
            string titulo = tipo == "danger" ? "Acceso Restringido" : "Control Biométrico";
            string script = $@"
                if (typeof Swal !== 'undefined') {{
                    Swal.fire({{
                        icon: '{icon}',
                        title: '{titulo}',
                        text: '{safeMsg}',
                        confirmButtonColor: '#00ffc8',
                        background: '#0a0e17',
                        color: '#ffffff',
                        timer: 3500,
                        timerProgressBar: true
                    }});
                }}
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "AlertaMensajeAcceso", script, true);

            ForzarVisibilidadPaneles();
            UpdatePanelPrincipal.Update();
        }

        private void ActualizarEstado(string mensaje, string tipo = "info")
        {
            lblEstado.Text = mensaje;
            lblEstado.CssClass = GetStatusClass(tipo);

            if (tipo == "success")
            {
                ActualizarBadgeEstado("statusResultado", "Éxito", "active");
                ActualizarBadgeEstado("statusPersonal", "Validado", "active");
            }
            else if (tipo == "danger")
            {
                ActualizarBadgeEstado("statusResultado", "Error", "inactive");
            }
            else
            {
                ActualizarBadgeEstado("statusResultado", "Info", "active");
            }

            UpdatePanelPrincipal.Update();
        }

        private void MostrarMensajeExito(string mensaje)
        {
            lblEstado.Text = "✅ " + mensaje;
            lblEstado.CssClass = "status-display success text-center d-block";
            divAlertValidacion.Attributes["class"] = "alert-military alert-military-success mt-3";
            iconAlertValidacion.Attributes["class"] = "bi bi-check-circle-fill me-2";
            lblMensajeValidacion.Text = HttpUtility.HtmlEncode(mensaje);
            pnlDetallesValidacion.Visible = true;
            UpdatePanelPrincipal.Update();
        }

        private string GetStatusClass(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "success":
                    return "status-display success text-center d-block";
                case "warning":
                    return "status-display waiting text-center d-block";
                case "danger":
                    return "status-display error text-center d-block";
                default:
                    return "status-display waiting text-center d-block";
            }
        }

        private void RegistrarEventoAuditoria(string modulo, string accion, string descripcion)
        {
            try
            {
                string email = Session["Email"]?.ToString();
                if (!string.IsNullOrEmpty(email))
                {
                    int idUsuario = registroSesionesL.ObtenerIdUsuarioPorEmail(email);
                    if (idUsuario > 0)
                    {
                        string ipEquipo = Request.UserHostAddress;
                        registroSesionesL.RegistrarEventoAuditoria(idUsuario, modulo, accion, descripcion, null, ipEquipo);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al registrar auditoría: " + ex.Message);
            }
        }

        private void ActivarAlertaForense(string titulo, string detalle, string codigoEvidencia)
        {
            try
            {
                pnlAlertaForense.Visible = true;
                lblTituloAlertaForense.Text = titulo;
                lblDetalleAlertaForense.Text = detalle;
                lblIdEvidenciaForense.Text = codigoEvidencia;
                UpdatePanelPrincipal.Update();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al activar alerta forense: " + ex.Message);
            }
        }

        private void MostrarAlertaTacticoMilitar(string titulo, string mensajeHtml, string icono)
        {
            lblEstado.Text = "🚨 " + titulo;
            lblEstado.CssClass = "status-display error text-center d-block";
            divAlertValidacion.Attributes["class"] = "alert-military alert-military-danger mt-3";
            iconAlertValidacion.Attributes["class"] = "bi bi-shield-slash-fill me-2 text-danger";
            lblMensajeValidacion.Text = mensajeHtml;
            pnlDetallesValidacion.Visible = true;

            string safeTitulo = HttpUtility.JavaScriptStringEncode(titulo);
            string safeHtml = HttpUtility.JavaScriptStringEncode(mensajeHtml);
            string script = $@"
                if (typeof Swal !== 'undefined') {{
                    Swal.fire({{
                        icon: '{icono}',
                        title: '{safeTitulo}',
                        html: '{safeHtml}',
                        confirmButtonText: 'ENTENDIDO / PROTOCOLO MILITAR',
                        confirmButtonColor: '#ff4d4d',
                        background: '#0a0e17',
                        color: '#ffffff',
                        timer: 4500,
                        timerProgressBar: true
                    }});
                }}
            ";
            ScriptManager.RegisterStartupScript(this, GetType(), "AlertaMilitarTactico", script, true);
            ForzarVisibilidadPaneles();
            UpdatePanelPrincipal.Update();
        }

        [WebMethod]
        public static string ProcesarImagenFacial(string imagenBase64)
        {
            try
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    success = true,
                    message = "Imagen procesada correctamente"
                });
            }
            catch (Exception ex)
            {
                return new JavaScriptSerializer().Serialize(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
