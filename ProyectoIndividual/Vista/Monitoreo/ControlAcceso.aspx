<%@ Page Title="Control de Acceso" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ControlAcceso.aspx.cs" Inherits="ProyectoIndividual.Vista.Monitoreo.ControlAcceso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">
    <link href="../Statics/CSS/ControlAcceso.css" rel="stylesheet" />
    <style>
        .method-tab-btn {
            background: rgba(15, 23, 42, 0.7);
            border: 1px solid rgba(255, 255, 255, 0.1);
            color: rgba(255, 255, 255, 0.7);
            padding: 12px 20px;
            border-radius: 12px;
            font-weight: 600;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            transition: all 0.3s ease;
            text-decoration: none;
        }
        .method-tab-btn:hover {
            color: #ffffff;
            background: rgba(30, 41, 59, 0.9);
            border-color: rgba(0, 255, 200, 0.3);
        }
        .method-tab-btn.active {
            background: linear-gradient(135deg, rgba(0, 255, 200, 0.2) 0%, rgba(0, 180, 216, 0.2) 100%);
            border-color: #00ffc8;
            color: #00ffc8;
            box-shadow: 0 0 15px rgba(0, 255, 200, 0.2);
        }
        .captured-thumb {
            width: 80px;
            height: 80px;
            border-radius: 10px;
            object-fit: cover;
            border: 1.5px solid rgba(0, 255, 200, 0.4);
            background: rgba(10, 14, 23, 0.8);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ScriptManager requerido para UpdatePanel -->
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
    <script src='<%= ResolveUrl("~/Vista/Statics/JS/ControlAcceso.js") %>'></script>
    
    <div class="container access-container">
        <div class="row justify-content-center">
            <div class="col-lg-12">

                <div class="access-card">

                    <!-- ===== ENCABEZADO TÁCTICO MILITAR ===== -->
                    <div class="access-header">
                        <h4>
                            <i class="bi bi-shield-check text-info"></i>
                            CONTROL DE ACCESO MILITAR &bull; BATALLÓN DE DRONES
                        </h4>
                        <div class="d-flex align-items-center gap-2">
                            <span class="header-badge">
                                <i class="bi bi-clock me-1"></i>
                                <asp:Label ID="lblFechaHora" runat="server" Text="Cargando..." />
                            </span>
                        </div>
                    </div>

                    <div class="card-body p-4">

                        <!-- ===== UPDATE PANEL PRINCIPAL ===== -->
                        <asp:UpdatePanel ID="UpdatePanelPrincipal" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>

                                <div class="row g-4">

                                    <!-- ======================================================== -->
                                    <!-- COLUMNA IZQUIERDA: CONSOLA DE IDENTIFICACIÓN & ESCANEO   -->
                                    <!-- ======================================================== -->
                                    <div class="col-lg-6">

                                        <!-- MÉTODOS DE ENTRADA / TABS -->
                                        <div class="panel-military">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-person-bounding-box"></i>MODALIDAD DE IDENTIFICACIÓN</h5>
                                                <span class="panel-status active" id="statusMetodo">
                                                    <i class="bi bi-broadcast"></i>Consola Lista
                                                </span>
                                            </div>
                                            <div class="panel-body">

                                                <div class="d-flex gap-2 mb-3">
                                                    <asp:LinkButton ID="btnReconocimientoFacial" runat="server"
                                                        CssClass="method-tab-btn flex-fill justify-content-center"
                                                        OnClick="btnReconocimientoFacial_Click"
                                                        CausesValidation="false">
                                                        <i class="bi bi-camera-video-fill"></i>
                                                        <span>Escaneo Facial en Vivo</span>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton ID="btnValidarDocumento" runat="server"
                                                        CssClass="method-tab-btn flex-fill justify-content-center"
                                                        OnClick="btnValidarDocumento_Click"
                                                        CausesValidation="false">
                                                        <i class="bi bi-person-vcard-fill"></i>
                                                        <span>Cédula / Manual</span>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton ID="btnHuella" runat="server"
                                                        CssClass="method-tab-btn justify-content-center"
                                                        OnClick="btnHuella_Click"
                                                        CausesValidation="false"
                                                        ToolTip="Validación por Huella Digital">
                                                        <i class="bi bi-fingerprint"></i>
                                                    </asp:LinkButton>
                                                </div>

                                                <!-- PANEL BIOMÉTRICO (CÁMARA HUD TÁCTICA) -->
                                                <asp:Panel ID="pnlBiometrico" runat="server" ClientIDMode="Static">
                                                    
                                                    <!-- SELECTOR DE FUENTE DE CÁMARA (INTEGRADA vs USB) -->
                                                    <div class="camera-device-selector mb-3 p-2 rounded" style="background: rgba(15, 23, 42, 0.85); border: 1px solid rgba(0, 255, 200, 0.25); box-shadow: 0 4px 15px rgba(0,0,0,0.3);">
                                                        <div class="d-flex align-items-center justify-content-between flex-wrap gap-2">
                                                            <div class="d-flex align-items-center gap-2" style="flex: 1; min-width: 240px;">
                                                                <i class="bi bi-camera-video-fill" style="color: #00ffc8; font-size: 1.15rem;"></i>
                                                                <div style="flex: 1;">
                                                                    <div class="d-flex align-items-center justify-content-between mb-1">
                                                                        <label for="cboDispositivosCamara" class="small fw-bold text-light m-0">
                                                                            Sensor Óptico:
                                                                        </label>
                                                                        <span id="badgeTipoCamara" class="badge" style="background: rgba(0, 255, 200, 0.15); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.3); font-size: 0.72rem;">
                                                                            Auto
                                                                        </span>
                                                                    </div>
                                                                    <select id="cboDispositivosCamara" class="form-select form-select-sm form-select-military" style="background: rgba(10, 14, 23, 0.95); color: #ffffff; border-color: rgba(0, 255, 200, 0.35); font-size: 0.85rem;" onchange="cambiarDispositivoCamara(this.value)">
                                                                        <option value="">🔍 Detectando cámaras (Integrada / USB)...</option>
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <div>
                                                                <button type="button" class="btn btn-sm btn-military-outline" style="white-space: nowrap; font-size: 0.82rem; padding: 6px 12px;" onclick="listarDispositivosCamara(true)" title="Volver a buscar cámaras conectadas por USB">
                                                                    <i class="bi bi-arrow-repeat"></i> Detectar USB
                                                                </button>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <!-- VISOR HUD DE CÁMARA MILITAR -->
                                                    <div class="hud-camera-container mb-3" id="cameraBox">
                                                        <!-- Esquinas HUD -->
                                                        <div class="hud-bracket tl"></div>
                                                        <div class="hud-bracket tr"></div>
                                                        <div class="hud-bracket bl"></div>
                                                        <div class="hud-bracket br"></div>

                                                        <!-- Retícula y Rayo Escáner -->
                                                        <div class="hud-crosshair"></div>
                                                        <div class="hud-scanline"></div>

                                                        <!-- Tag en Vivo -->
                                                        <div class="hud-live-tag">
                                                            <span class="pulse-dot"></span>
                                                            <span>ESCÁNER FACIAL MILITAR</span>
                                                        </div>

                                                        <video id="video" autoplay playsinline muted></video>
                                                        <canvas id="canvas" style="display: none;"></canvas>

                                                        <div class="camera-placeholder text-center p-4" id="cameraPlaceholder">
                                                            <i class="bi bi-camera-video-off display-4 text-muted d-block mb-2"></i>
                                                            <p class="text-light fw-bold m-0">Cámara del equipo en reposo</p>
                                                            <small class="text-muted">Presione "Iniciar Cámara" para activar el sensor biométrico WebRTC</small>
                                                        </div>
                                                    </div>

                                                    <!-- BARRA DE ACCIÓN TÁCTICA DE CÁMARA -->
                                                    <div class="d-flex justify-content-between align-items-center gap-2 flex-wrap mb-3">
                                                        <div class="d-flex gap-2">
                                                            <button type="button" class="btn btn-military-primary" onclick="iniciarCamara()">
                                                                <i class="bi bi-play-fill"></i> Iniciar
                                                            </button>
                                                            <button type="button" class="btn btn-military-danger" onclick="detenerCamara()">
                                                                <i class="bi bi-stop-fill"></i> Detener
                                                            </button>
                                                        </div>

                                                        <div>
                                                            <button type="button" class="btn btn-military-primary" style="background: linear-gradient(135deg, #38bdf8 0%, #00ffc8 100%); color: #0a0e17; font-weight: 700;" onclick="capturarYValidarFacial()">
                                                                <i class="bi bi-camera-fill"></i> Capturar y Escanear Rostro
                                                            </button>
                                                        </div>
                                                    </div>

                                                    <div class="d-flex align-items-center justify-content-between p-2 rounded" style="background: rgba(10, 14, 23, 0.5); border: 1px solid rgba(255,255,255,0.08);">
                                                        <div class="d-flex align-items-center gap-2">
                                                            <asp:Image ID="imgCaptura" runat="server" ClientIDMode="Static"
                                                                CssClass="captured-thumb"
                                                                ImageUrl="https://placehold.co/80x80/060b13/00ffc8?text=Snapshot"
                                                                AlternateText="Toma de cámara" />
                                                            <div>
                                                                <small class="text-muted d-block">Sensor de Imagen:</small>
                                                                <span id="estadoCamara" class="small text-light">Esperando activación de cámara...</span>
                                                            </div>
                                                        </div>

                                                        <asp:HiddenField ID="hfImagenBase64" runat="server" ClientIDMode="Static" />
                                                        <asp:HiddenField ID="hfImagenBase64Segunda" runat="server" ClientIDMode="Static" />
                                                        <asp:HiddenField ID="hfPruebaVidaScore" runat="server" ClientIDMode="Static" />
                                                        
                                                        <asp:Button ID="btnValidarFacial" runat="server" ClientIDMode="Static"
                                                            Text="Validar Rostro" OnClick="btnValidarFacial_Click"
                                                            CssClass="visually-hidden" UseSubmitBehavior="false" />
                                                    </div>

                                                </asp:Panel>

                                                <!-- INGRESO MANUAL POR DOCUMENTO -->
                                                <div class="row align-items-end g-2 mt-2">
                                                    <div class="col-md-8">
                                                        <label class="form-label-military" for="<%= txtDocumento.ClientID %>">
                                                            <i class="bi bi-card-heading me-1"></i>Número de Cédula o Documento:
                                                        </label>
                                                        <asp:TextBox ID="txtDocumento" runat="server"
                                                            CssClass="form-control form-control-military"
                                                            placeholder="Ej: 10203040 o CC-123456" />
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:Button ID="btnBuscarDocumento" runat="server"
                                                            CssClass="btn btn-military-primary w-100"
                                                            Text="Consultar Cédula"
                                                            OnClick="btnBuscarDocumento_Click" />
                                                    </div>
                                                </div>

                                                <!-- ENTRENAMIENTO Y SINCRONIZACIÓN BIOMÉTRICA -->
                                                <div class="alert-military mt-3" style="background: rgba(212, 175, 55, 0.06); border-color: rgba(212, 175, 55, 0.2);">
                                                    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                                                        <div>
                                                            <strong style="color: #ffd700;"><i class="bi bi-cpu-fill me-1"></i> Base Biométrica:</strong>
                                                            <small class="text-light d-block opacity-75">
                                                                <asp:Label ID="lblEstadoEntrenamiento" runat="server" Text="Entrenado con fotos del personal" />
                                                            </small>
                                                        </div>
                                                        <div class="d-flex gap-2">
                                                            <asp:Button ID="btnSincronizarFotos" runat="server"
                                                                CssClass="btn btn-sm btn-military-outline"
                                                                Text="🔄 Sincronizar Fotos del Personal"
                                                                OnClick="btnSincronizarFotos_Click"
                                                                UseSubmitBehavior="false" />
                                                            <asp:Button ID="btnEntrenarModelo" runat="server"
                                                                CssClass="btn btn-sm btn-military-outline"
                                                                Text="Re-entrenar"
                                                                OnClick="btnEntrenarModelo_Click"
                                                                UseSubmitBehavior="false" />
                                                        </div>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>

                                    </div>

                                    <!-- ======================================================== -->
                                    <!-- COLUMNA DERECHA: CONSOLA DE TRAZABILIDAD, FICHA & PASO 2 -->
                                    <!-- ======================================================== -->
                                    <div class="col-lg-6">

                                        <!-- PANEL DE ESTADO / RESULTADO DE VALIDACIÓN -->
                                        <div class="panel-military" id="pnlResultadoContainer">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-shield-lock-fill"></i>ESTADO OPERATIVO DEL ACCESO</h5>
                                                <span class="panel-status waiting" id="statusResultado">
                                                    <i class="bi bi-clock-history"></i>En espera
                                                </span>
                                            </div>
                                            <div class="panel-body">

                                                <!-- BADGE DE CLASIFICACIÓN (INTERNO vs VISITANTE) -->
                                                <div class="text-center mb-3">
                                                    <span id="badgeClasificacion" runat="server" class="badge-classification badge-classification-internal" visible="false">
                                                        <i class="bi bi-person-check-fill"></i>
                                                        <asp:Literal ID="litTextoClasificacion" runat="server">PERSONAL INTERNO MILITAR</asp:Literal>
                                                    </span>
                                                </div>

                                                <!-- ALERTA FORENSE / DEFCON TÁCTICA -->
                                                <asp:Panel ID="pnlAlertaForense" runat="server" ClientIDMode="Static" Visible="false"
                                                    CssClass="alert-military alert-military-danger mb-3" style="border: 1.5px solid #ff4d4d; background: rgba(255, 77, 77, 0.08);">
                                                    <div class="d-flex align-items-center gap-3">
                                                        <div style="font-size: 1.8rem; color: #ff4d4d;">
                                                            <i class="bi bi-shield-slash-fill"></i>
                                                        </div>
                                                        <div class="flex-grow-1">
                                                            <strong class="d-block text-danger font-monospace" style="letter-spacing: 1px; font-size: 0.9rem;">
                                                                <asp:Label ID="lblTituloAlertaForense" runat="server" Text="ALERTA DE SEGURIDAD BIOMÉTRICA" />
                                                            </strong>
                                                            <small class="text-light opacity-90 d-block mt-1">
                                                                <asp:Label ID="lblDetalleAlertaForense" runat="server" />
                                                            </small>
                                                            <div class="mt-2 d-flex gap-2 align-items-center">
                                                                <span class="badge" style="background: rgba(255, 77, 77, 0.25); color: #ff6b6b; border: 1px solid rgba(255, 77, 77, 0.4); font-size: 0.7rem;">CADENA DE CUSTODIA</span>
                                                                <span class="small font-monospace" style="color: #ffd700;">
                                                                    <asp:Label ID="lblIdEvidenciaForense" runat="server" />
                                                                </span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <asp:Panel ID="pnlEstado" runat="server" ClientIDMode="Static">
                                                    <asp:Label ID="lblEstado" runat="server" CssClass="status-display waiting text-center d-block">
                                                        <i class="bi bi-hourglass-split me-1"></i>
                                                        Esperando captura facial o ingreso de documento...
                                                    </asp:Label>
                                                </asp:Panel>

                                                <!-- ALERTA DETALLADA DE VALIDACIÓN -->
                                                <asp:Panel ID="pnlDetallesValidacion" runat="server" ClientIDMode="Static" Visible="false">
                                                    <div id="divAlertValidacion" runat="server" class="alert-military alert-military-success mt-3">
                                                        <i id="iconAlertValidacion" runat="server" class="bi bi-check-circle-fill me-2"></i>
                                                        <asp:Label ID="lblMensajeValidacion" runat="server" />
                                                    </div>
                                                    <div class="mt-3 text-center">
                                                        <asp:LinkButton ID="btnNuevoEscaneo" runat="server"
                                                            CssClass="btn btn-sm btn-military-outline w-100"
                                                            OnClick="btnReconocimientoFacial_Click"
                                                            CausesValidation="false">
                                                            <i class="bi bi-arrow-repeat me-1"></i> Realizar Nueva Validación / Escaneo Facial
                                                        </asp:LinkButton>
                                                    </div>
                                                </asp:Panel>

                                            </div>
                                        </div>

                                        <!-- FICHA DE DATOS DEL MILITAR / SUJETO VALIDADO -->
                                        <div class="panel-military">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-person-badge-fill"></i>EXPEDIENTE DE IDENTIDAD</h5>
                                                <span class="panel-status" id="statusPersonal">
                                                    <i class="bi bi-person-check"></i>Datos del Sujeto
                                                </span>
                                            </div>
                                            <div class="panel-body">

                                                <asp:UpdatePanel ID="UpdatePanelDatos" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        
                                                        <asp:Panel ID="panelResultado" runat="server" ClientIDMode="Static" Visible="false">
                                                            <div class="personal-card">
                                                                <div class="row align-items-center">
                                                                    <div class="col-md-3 text-center">
                                                                        <asp:Image ID="imgFoto" runat="server" CssClass="photo-frame"
                                                                            AlternateText="Foto del personal"
                                                                            ImageUrl="https://placehold.co/120x140/1a1a2e/00ffc8?text=Sin+Foto" />
                                                                    </div>
                                                                    <div class="col-md-9">
                                                                        <div class="row">
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-person-fill"></i> Nombre Completo</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblNombreCompleto" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-card-text"></i> Documento</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblDocumento" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-award-fill"></i> Rango / Grado</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblRango" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-buildings-fill"></i> Unidad / Destino</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblUnidad" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-person-lines-fill"></i> Tipo de Personal</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblTipoPersonal" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-telephone-fill"></i> Teléfono</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblTelefono" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-geo-alt-fill"></i> Estado de Presencia</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblEstadoPresencia" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-md-6 mb-2">
                                                                                <div class="info-label"><i class="bi bi-stopwatch-fill"></i> Tiempo de Permanencia</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblTiempoPermanencia" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-12" style="display:none;">
                                                                                <asp:Label ID="lblCedulaCivil" runat="server" />
                                                                                <asp:Label ID="lblCedulaMilitar" runat="server" />
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>

                                                    </ContentTemplate>
                                                </asp:UpdatePanel>

                                                <asp:Panel ID="pnlSinDatos" runat="server" ClientIDMode="Static">
                                                    <div class="alert-military text-center p-4">
                                                        <i class="bi bi-person-badge fs-2 text-info d-block mb-2"></i>
                                                        Realice una toma con el sensor facial o consulte una cédula para visualizar el expediente.
                                                    </div>
                                                </asp:Panel>

                                                <!-- ======================================================== -->
                                                <!-- PROTOCOLO EN DOS PASOS: AUTORIZACIÓN DE VISITANTE        -->
                                                <!-- ======================================================== -->
                                                <asp:Panel ID="pnlPaso2Visitante" runat="server" Visible="false" ClientIDMode="Static">
                                                    <div class="visitor-protocol-box">
                                                        <div class="visitor-protocol-title">
                                                            <i class="bi bi-shield-exclamation fs-4"></i>
                                                            <span>PASO 2: PROTOCOLO DE AUTORIZACIÓN DE VISITANTE EXTERNO</span>
                                                        </div>
                                                        <p class="small text-light opacity-75 mb-3">
                                                            La persona ha sido clasificada como <strong>Visitante</strong>. Complete la información requerida por la guardia para registrar la entrada.
                                                        </p>

                                                        <div class="row g-3">
                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-person-vcard"></i> Cédula del Visitante:
                                                                </label>
                                                                <asp:TextBox ID="txtVisitanteCedula" runat="server" CssClass="form-control form-control-military" ReadOnly="true" />
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-person-fill"></i> Nombre Completo:
                                                                </label>
                                                                <asp:TextBox ID="txtVisitanteNombre" runat="server" CssClass="form-control form-control-military" placeholder="Nombres y apellidos del visitante" />
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-chat-left-text-fill"></i> Motivo del Ingreso:
                                                                </label>
                                                                <asp:DropDownList ID="ddlMotivoVisita" runat="server" CssClass="form-select form-control-military">
                                                                    <asp:ListItem Text="Trámite Administrativo / Comandancia" Value="Trámite Administrativo" />
                                                                    <asp:ListItem Text="Visita a Personal Militar de Guardia" Value="Visita Familiar/Militar" />
                                                                    <asp:ListItem Text="Proveedor / Entrega de Suministros" Value="Proveedor Logístico" />
                                                                    <asp:ListItem Text="Mantenimiento de Instalaciones o Drones" Value="Mantenimiento Técnico" />
                                                                    <asp:ListItem Text="Comisión Especial de Auditoría" Value="Comisión de Inspección" />
                                                                    <asp:ListItem Text="Otro Motivo Oficial" Value="Otro Motivo" />
                                                                </asp:DropDownList>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-geo-fill"></i> Dependencia Militar de Destino:
                                                                </label>
                                                                <asp:DropDownList ID="ddlAreaDestino" runat="server" CssClass="form-select form-control-military">
                                                                    <asp:ListItem Text="Comando de Batallón" Value="Comando General" />
                                                                    <asp:ListItem Text="Hangar de Operación de Drones" Value="Hangar de Drones" />
                                                                    <asp:ListItem Text="Bloque Administrativo / Talento Humano" Value="Bloque Administrativo" />
                                                                    <asp:ListItem Text="Casino de Oficiales y Suboficiales" Value="Casino Militar" />
                                                                    <asp:ListItem Text="Almacén de Armamento y Material" Value="Almacén de Armamento" />
                                                                    <asp:ListItem Text="Poblado Militar / Guardia Principal" Value="Guardia Principal" />
                                                                </asp:DropDownList>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-shield-person"></i> Oficial / Funcionario que Autoriza:
                                                                </label>
                                                                <asp:DropDownList ID="ddlOficialAutoriza" runat="server" CssClass="form-select form-control-military">
                                                                    <asp:ListItem Text="-- Seleccione Oficial Receptor --" Value="0" />
                                                                </asp:DropDownList>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-tag-fill"></i> Gafete / Escarapela de Visitante #:
                                                                </label>
                                                                <asp:TextBox ID="txtNumeroGafete" runat="server" CssClass="form-control form-control-military" 
                                                                    placeholder="Ej: GAF-012" MaxLength="20" />
                                                            </div>
                                                        </div>

                                                        <div class="d-flex justify-content-end gap-2 mt-3 pt-3 border-top border-secondary border-opacity-25">
                                                            <asp:Button ID="btnCancelarPaso2" runat="server" CssClass="btn btn-military-outline" 
                                                                Text="Cancelar Protocolo" OnClick="btnCancelarPaso2_Click" CausesValidation="false" />
                                                            <asp:Button ID="btnConfirmarPaso2Visitante" runat="server" CssClass="btn btn-military-primary" 
                                                                Text="✔ Autorizar y Registrar Entrada de Visitante" OnClick="btnConfirmarPaso2Visitante_Click" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                            </div>
                                        </div>

                                    </div>

                                </div>

                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnBuscarDocumento" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnValidarDocumento" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnReconocimientoFacial" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnHuella" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnValidarFacial" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnSincronizarFotos" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnConfirmarPaso2Visitante" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnCancelarPaso2" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="btnNuevoEscaneo" EventName="Click" />
                            </Triggers>
                        </asp:UpdatePanel>

                    </div>
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">
        // Manejador del ciclo de vida UpdatePanel para persistir el estado de la cámara y snapshot
        if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function (sender, args) {
                if (args && args.get_error()) {
                    console.error('Error en postback:', args.get_error());
                    args.set_errorHandled(true);
                }
                if (typeof onPostbackCompleto === 'function') {
                    onPostbackCompleto(sender, args);
                }
            });
        }
    </script>

</asp:Content>