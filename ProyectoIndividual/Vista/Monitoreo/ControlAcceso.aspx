<%@ Page Title="Control de Acceso" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ControlAcceso.aspx.cs" Inherits="ProyectoIndividual.Vista.Monitoreo.ControlAcceso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">
    <link href="../Statics/CSS/ControlAcceso.css?v=2.1" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ScriptManager requerido para UpdatePanel -->
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
    <script src='<%= ResolveUrl("~/Vista/Statics/JS/ControlAcceso.js?v=2.1") %>'></script>
    
    <div class="container-fluid access-container">
        <div class="row justify-content-center">
            <div class="col-12">

                <!-- ===== UPDATE PANEL PRINCIPAL ===== -->
                <asp:UpdatePanel ID="UpdatePanelPrincipal" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>

                        <div class="access-card">

                            <!-- ===== BARRA SUPERIOR COMPACTA: TÍTULO + ESTADO BIOMÉTRICO + RELOJ ===== -->
                            <div class="access-header">
                                <h4>
                                    <i class="bi bi-shield-check text-info"></i>
                                    CONTROL DE ACCESO MILITAR &bull; BATALLÓN DE DRONES
                                </h4>

                                <div class="header-toolbar">
                                    <!-- Estado de Base Biométrica y botones rápidos -->
                                    <div class="biometric-sync-pill" title="Estado del motor biométrico ArcFace + LBPH">
                                        <i class="bi bi-cpu-fill"></i>
                                        <asp:Label ID="lblEstadoEntrenamiento" runat="server" Text="Biometría lista" />
                                    </div>

                                    <asp:Button ID="btnSincronizarFotos" runat="server"
                                        CssClass="btn btn-sm btn-military-outline py-1 px-2"
                                         Style="font-size: 0.72rem;"
                                        Text="🔄 Sincronizar Base"
                                        ToolTip="Sincronizar fotos del personal con el motor biométrico"
                                        OnClick="btnSincronizarFotos_Click"
                                        UseSubmitBehavior="false" />

                                    <asp:Button ID="btnEntrenarModelo" runat="server"
                                        CssClass="btn btn-sm btn-military-outline py-1 px-2"
                                        Style="font-size: 0.72rem;"
                                        Text="⚡ Calibrar"
                                        ToolTip="Re-entrenar modelo local"
                                        OnClick="btnEntrenarModelo_Click"
                                        UseSubmitBehavior="false" />

                                    <span class="header-badge">
                                        <i class="bi bi-clock me-1"></i>
                                        <asp:Label ID="lblFechaHora" runat="server" Text="Cargando..." />
                                    </span>
                                </div>
                            </div>

                            <div class="card-body p-2 px-3">

                                <div class="row g-2">

                                    <!-- ======================================================== -->
                                    <!-- COLUMNA IZQUIERDA: CÁMARA Y CONTROLES DE IDENTIFICACIÓN   -->
                                    <!-- ======================================================== -->
                                    <div class="col-lg-6">

                                        <div class="panel-military mb-0">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-camera-video-fill"></i>1. TERMINAL DE IDENTIFICACIÓN</h5>
                                                <span class="panel-status active" id="statusMetodo">
                                                    <i class="bi bi-broadcast"></i>Sensor Listo
                                                </span>
                                            </div>

                                            <div class="panel-body">

                                                <!-- PESTAÑAS DE MODO DE ACCESO (3 BOTONES ORDENADOS) -->
                                                <div class="method-tabs-grid">
                                                    <asp:LinkButton ID="btnReconocimientoFacial" runat="server"
                                                        CssClass="method-tab-btn active"
                                                        OnClick="btnReconocimientoFacial_Click"
                                                        CausesValidation="false">
                                                        <i class="bi bi-person-bounding-box"></i>
                                                        <span>Escaneo Facial</span>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton ID="btnValidarDocumento" runat="server"
                                                        CssClass="method-tab-btn"
                                                        OnClick="btnValidarDocumento_Click"
                                                        CausesValidation="false">
                                                        <i class="bi bi-person-vcard-fill"></i>
                                                        <span>Cédula / Manual</span>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton ID="btnHuella" runat="server"
                                                        CssClass="method-tab-btn"
                                                        OnClick="btnHuella_Click"
                                                        CausesValidation="false"
                                                        ToolTip="Validación por Huella Digital">
                                                        <i class="bi bi-fingerprint"></i>
                                                        <span>Huella</span>
                                                    </asp:LinkButton>
                                                </div>

                                                <!-- PANEL BIOMÉTRICO (CÁMARA HUD + BOTONES PRINCIPALES VISIBLES) -->
                                                <asp:Panel ID="pnlBiometrico" runat="server" ClientIDMode="Static">

                                                    <!-- BARRA COMPACTA DE SELECCIÓN DE CÁMARA + SWITCH CENTINELA -->
                                                    <div class="camera-top-bar">
                                                        <div class="camera-select-group">
                                                            <i class="bi bi-webcam-fill" style="color: #00ffc8; font-size: 0.95rem;"></i>
                                                            <select id="cboDispositivosCamara" class="form-select form-select-sm form-select-military" onchange="cambiarDispositivoCamara(this.value)">
                                                                <option value="">Detectando cámaras...</option>
                                                            </select>
                                                            <span id="badgeTipoCamara" class="badge d-none d-xl-inline-block" style="background: rgba(0, 255, 200, 0.12); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.3); font-size: 0.65rem;">
                                                                Auto
                                                            </span>
                                                            <button type="button" class="btn btn-sm btn-military-outline py-1 px-2" onclick="listarDispositivosCamara(true)" title="Buscar cámaras USB">
                                                                <i class="bi bi-usb-symbol"></i>
                                                            </button>
                                                        </div>

                                                        <div class="form-check form-switch centinela-switch-box m-0" title="Activa o desactiva el escaneo automático sin oprimir botones">
                                                            <input class="form-check-input m-0" type="checkbox" id="chkModoCentinela" onchange="toggleModoCentinela(this.checked)" style="cursor: pointer; width: 2em; height: 1.05em;">
                                                            <label class="form-check-label" for="chkModoCentinela">
                                                                <i class="bi bi-radar"></i> AUTO-CENTINELA
                                                            </label>
                                                        </div>
                                                    </div>

                                                    <!-- VISOR DE CÁMARA COMPACTO CON MINIATURA INTEGRADA -->
                                                    <div class="hud-camera-container" id="cameraBox">
                                                        <div class="hud-bracket tl"></div>
                                                        <div class="hud-bracket tr"></div>
                                                        <div class="hud-bracket bl"></div>
                                                        <div class="hud-bracket br"></div>

                                                        <div class="hud-crosshair"></div>
                                                        <div class="hud-scanline"></div>

                                                        <div class="hud-live-tag">
                                                            <span class="pulse-dot"></span>
                                                            <span>VISOR BIOMÉTRICO</span>
                                                        </div>

                                                        <div id="hudCentinelaTag" class="hud-centinela-tag off">
                                                            <span class="centinela-radar-pulse"></span>
                                                            <span id="hudCentinelaTexto">MODO MANUAL: Presione Escanear</span>
                                                        </div>

                                                        <video id="video" autoplay playsinline muted></video>
                                                        <canvas id="canvas" style="display: none;"></canvas>

                                                        <div class="camera-placeholder text-center p-3" id="cameraPlaceholder">
                                                            <i class="bi bi-camera-video-off fs-2 text-muted d-block mb-1"></i>
                                                            <p class="text-light fw-bold m-0" style="font-size: 0.85rem;">Cámara en espera</p>
                                                            <small class="text-muted" style="font-size: 0.74rem;">Presione "1. Encender" para activar el video</small>
                                                        </div>

                                                        <!-- Estado de cámara abajo a la izquierda -->
                                                        <div class="hud-camera-status">
                                                            <span id="estadoCamara">Esperando activación...</span>
                                                        </div>

                                                        <!-- Miniatura de última captura integrada en esquina inferior derecha -->
                                                        <div class="hud-snapshot-overlay" title="Última captura enviada al motor biométrico">
                                                            <asp:Image ID="imgCaptura" runat="server" ClientIDMode="Static"
                                                                CssClass="captured-thumb"
                                                                ImageUrl="https://placehold.co/80x80/060b13/00ffc8?text=Foto"
                                                                AlternateText="Captura" />
                                                            <span>CAPTURA</span>
                                                        </div>
                                                    </div>

                                                    <!-- BOTONERA PRINCIPAL DE CÁMARA: 3 BOTONES GRANDES, CLAROS Y EN FILA -->
                                                    <div class="camera-actions-grid">
                                                        <button type="button" class="btn btn-military-outline" onclick="iniciarCamara()" title="Encender cámara web">
                                                            <i class="bi bi-play-circle-fill text-success"></i> 1. Encender
                                                        </button>

                                                        <button type="button" class="btn btn-military-scan" onclick="capturarYValidarFacial()" title="Tomar foto ahora y validar identidad">
                                                            <i class="bi bi-camera-fill"></i> 2. ESCANEAR ROSTRO AHORA
                                                        </button>

                                                        <button type="button" class="btn btn-military-danger" onclick="detenerCamara()" title="Apagar cámara web">
                                                            <i class="bi bi-stop-circle-fill"></i> 3. Apagar
                                                        </button>
                                                    </div>

                                                    <!-- Campos ocultos para envío biométrico al servidor -->
                                                    <asp:HiddenField ID="hfImagenBase64" runat="server" ClientIDMode="Static" />
                                                    <asp:HiddenField ID="hfImagenBase64Segunda" runat="server" ClientIDMode="Static" />
                                                    <asp:HiddenField ID="hfPruebaVidaScore" runat="server" ClientIDMode="Static" />
                                                    
                                                    <asp:Button ID="btnValidarFacial" runat="server" ClientIDMode="Static"
                                                        Text="Validar Rostro" OnClick="btnValidarFacial_Click"
                                                        CssClass="visually-hidden" UseSubmitBehavior="false" />

                                                </asp:Panel>

                                                <!-- BARRA COMPACTA DE VALIDACIÓN MANUAL POR CÉDULA (SIEMPRE ACCESIBLE) -->
                                                <div class="manual-doc-bar">
                                                    <div class="doc-input-wrap">
                                                        <label class="form-label-military" for="<%= txtDocumento.ClientID %>">
                                                            <i class="bi bi-person-vcard me-1"></i>Ingreso o Consulta Rápida por Cédula / Documento:
                                                        </label>
                                                        <asp:TextBox ID="txtDocumento" runat="server" ClientIDMode="Static"
                                                            CssClass="form-control form-control-military"
                                                            placeholder="Escriba N° de Cédula (ej: 12345) y presione Validar..." />
                                                    </div>
                                                    <div>
                                                        <asp:Button ID="btnBuscarDocumento" runat="server" ClientIDMode="Static"
                                                            CssClass="btn btn-military-primary"
                                                            Text="✔ Validar Cédula"
                                                            OnClick="btnBuscarDocumento_Click" />
                                                    </div>
                                                </div>

                                            </div>
                                        </div>

                                    </div>

                                    <!-- ======================================================== -->
                                    <!-- COLUMNA DERECHA: RESULTADO DE ACCESO Y FICHA DEL MILITAR -->
                                    <!-- ======================================================== -->
                                    <div class="col-lg-6">

                                        <!-- PANEL DE ESTADO OPERATIVO DEL ACCESO -->
                                        <div class="panel-military" id="pnlResultadoContainer">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-shield-lock-fill"></i>2. RESULTADO DE VALIDACIÓN</h5>
                                                <span class="panel-status waiting" id="statusResultado">
                                                    <i class="bi bi-clock-history"></i>En espera
                                                </span>
                                            </div>
                                            <div class="panel-body">

                                                <!-- BADGE DE CLASIFICACIÓN (INTERNO vs VISITANTE) -->
                                                <div class="text-center">
                                                    <span id="badgeClasificacion" runat="server" class="badge-classification badge-classification-internal" visible="false">
                                                        <i class="bi bi-person-check-fill"></i>
                                                        <asp:Literal ID="litTextoClasificacion" runat="server">PERSONAL INTERNO MILITAR</asp:Literal>
                                                    </span>
                                                </div>

                                                <!-- ALERTA FORENSE / SEGURIDAD BIOMÉTRICA -->
                                                <asp:Panel ID="pnlAlertaForense" runat="server" ClientIDMode="Static" Visible="false"
                                                    CssClass="alert-military alert-military-danger mb-2" style="border: 1.5px solid #ff4d4d; background: rgba(255, 77, 77, 0.08);">
                                                    <div class="d-flex align-items-center gap-2">
                                                        <div style="font-size: 1.4rem; color: #ff4d4d;">
                                                            <i class="bi bi-shield-slash-fill"></i>
                                                        </div>
                                                        <div class="flex-grow-1">
                                                            <strong class="d-block text-danger font-monospace" style="font-size: 0.8rem;">
                                                                <asp:Label ID="lblTituloAlertaForense" runat="server" Text="ALERTA DE SEGURIDAD BIOMÉTRICA" />
                                                            </strong>
                                                            <small class="text-light opacity-90 d-block" style="font-size: 0.75rem;">
                                                                <asp:Label ID="lblDetalleAlertaForense" runat="server" />
                                                            </small>
                                                            <div class="mt-1 d-flex gap-2 align-items-center">
                                                                <span class="badge" style="background: rgba(255, 77, 77, 0.25); color: #ff6b6b; border: 1px solid rgba(255, 77, 77, 0.4); font-size: 0.65rem;">EVIDENCIA</span>
                                                                <span class="small font-monospace" style="color: #ffd700; font-size: 0.72rem;">
                                                                    <asp:Label ID="lblIdEvidenciaForense" runat="server" />
                                                                </span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                                <asp:Panel ID="pnlEstado" runat="server" ClientIDMode="Static">
                                                    <asp:Label ID="lblEstado" runat="server" ClientIDMode="Static" CssClass="status-display waiting text-center d-block">
                                                        <i class="bi bi-hourglass-split me-1"></i>
                                                        Esperando escaneo facial o consulta de cédula...
                                                    </asp:Label>
                                                </asp:Panel>

                                                <!-- DETALLE DE LA VALIDACIÓN -->
                                                <asp:Panel ID="pnlDetallesValidacion" runat="server" ClientIDMode="Static" Visible="false">
                                                    <div id="divAlertValidacion" runat="server" class="alert-military alert-military-success mt-2">
                                                        <i id="iconAlertValidacion" runat="server" class="bi bi-check-circle-fill me-1"></i>
                                                        <asp:Label ID="lblMensajeValidacion" runat="server" />
                                                    </div>
                                                    <div class="mt-2 text-end">
                                                        <asp:LinkButton ID="btnNuevoEscaneo" runat="server"
                                                            CssClass="btn btn-sm btn-military-outline py-1 px-3"
                                                            OnClick="btnReconocimientoFacial_Click"
                                                            CausesValidation="false">
                                                            <i class="bi bi-arrow-repeat me-1"></i> Limpiar / Nuevo Escaneo
                                                        </asp:LinkButton>
                                                    </div>
                                                </asp:Panel>

                                            </div>
                                        </div>

                                        <!-- FICHA DE DATOS DEL MILITAR / SUJETO VALIDADO -->
                                        <div class="panel-military mb-0">
                                            <div class="panel-header">
                                                <h5><i class="bi bi-person-badge-fill"></i>3. EXPEDIENTE DE IDENTIDAD</h5>
                                                <span class="panel-status waiting" id="statusPersonal">
                                                    <i class="bi bi-person-check"></i>Datos del Sujeto
                                                </span>
                                            </div>
                                            <div class="panel-body">

                                                <asp:UpdatePanel ID="UpdatePanelDatos" runat="server" UpdateMode="Always">
                                                    <ContentTemplate>
                                                        
                                                        <asp:Panel ID="panelResultado" runat="server" ClientIDMode="Static" Visible="false">
                                                            <div class="personal-card">
                                                                <div class="row align-items-center g-2">
                                                                    <div class="col-sm-3 text-center">
                                                                        <asp:Image ID="imgFoto" runat="server" CssClass="photo-frame"
                                                                            AlternateText="Foto del personal"
                                                                            ImageUrl="https://placehold.co/96x112/1a1a2e/00ffc8?text=Foto" />
                                                                    </div>
                                                                    <div class="col-sm-9">
                                                                        <div class="row g-2">
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-person-fill"></i> Nombre Completo</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblNombreCompleto" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-card-text"></i> Documento</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblDocumento" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-award-fill"></i> Rango / Grado</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblRango" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-buildings-fill"></i> Unidad / Destino</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblUnidad" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-person-lines-fill"></i> Tipo de Personal</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblTipoPersonal" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-telephone-fill"></i> Teléfono</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblTelefono" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-geo-alt-fill"></i> Presencia en Base</div>
                                                                                <div class="info-value">
                                                                                    <asp:Label ID="lblEstadoPresencia" runat="server" Text="---" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-6">
                                                                                <div class="info-label"><i class="bi bi-stopwatch-fill"></i> Permanencia</div>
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
                                                    <div class="alert-military text-center p-3">
                                                        <i class="bi bi-person-bounding-box fs-3 text-info d-block mb-1"></i>
                                                        <span class="fw-semibold d-block text-light" style="font-size: 0.85rem;">Expediente listo para consulta</span>
                                                        <small class="text-muted">Presione <strong>"2. ESCANEAR ROSTRO AHORA"</strong> o valide un número de cédula para mostrar la ficha del personal y registrar su entrada/salida.</small>
                                                    </div>
                                                </asp:Panel>

                                                <!-- ======================================================== -->
                                                <!-- PROTOCOLO EN DOS PASOS: AUTORIZACIÓN DE VISITANTE        -->
                                                <!-- ======================================================== -->
                                                <asp:Panel ID="pnlPaso2Visitante" runat="server" Visible="false" ClientIDMode="Static">
                                                    <div class="visitor-protocol-box">
                                                        <div class="visitor-protocol-title">
                                                            <i class="bi bi-shield-exclamation fs-5"></i>
                                                            <span>PASO 2: AUTORIZACIÓN DE VISITANTE EXTERNO</span>
                                                        </div>

                                                        <div class="row g-2">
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
                                                                <asp:TextBox ID="txtVisitanteNombre" runat="server" CssClass="form-control form-control-military" placeholder="Nombres y apellidos" />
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
                                                                    <i class="bi bi-geo-fill"></i> Dependencia de Destino:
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
                                                                    <i class="bi bi-shield-person"></i> Oficial que Autoriza:
                                                                </label>
                                                                <asp:DropDownList ID="ddlOficialAutoriza" runat="server" CssClass="form-select form-control-military">
                                                                    <asp:ListItem Text="-- Seleccione Oficial Receptor --" Value="0" />
                                                                </asp:DropDownList>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <label class="form-label-military">
                                                                    <i class="bi bi-tag-fill"></i> Gafete Asignado #:
                                                                </label>
                                                                <asp:TextBox ID="txtNumeroGafete" runat="server" CssClass="form-control form-control-military" 
                                                                    placeholder="Ej: GAF-012" MaxLength="20" />
                                                            </div>
                                                        </div>

                                                        <div class="d-flex justify-content-end gap-2 mt-2 pt-2 border-top border-secondary border-opacity-25">
                                                            <asp:Button ID="btnCancelarPaso2" runat="server" CssClass="btn btn-sm btn-military-outline" 
                                                                Text="Cancelar" OnClick="btnCancelarPaso2_Click" CausesValidation="false" />
                                                            <asp:Button ID="btnConfirmarPaso2Visitante" runat="server" CssClass="btn btn-sm btn-military-primary" 
                                                                Text="✔ Autorizar Entrada de Visitante" OnClick="btnConfirmarPaso2Visitante_Click" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>

                                            </div>
                                        </div>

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
                        <asp:AsyncPostBackTrigger ControlID="btnEntrenarModelo" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnConfirmarPaso2Visitante" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnCancelarPaso2" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnNuevoEscaneo" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>

            </div>
        </div>
    </div>

    <script type="text/javascript">
        if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (!prm._controlAccesoRegistrado) {
                prm._controlAccesoRegistrado = true;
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
        }
    </script>

</asp:Content>
