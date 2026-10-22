<%@ Page Title="Registro Personal" MasterPageFile="~/Vista/MasterPages/Site1.Master" Language="C#" AutoEventWireup="true" CodeBehind="RegistroPersonal.aspx.cs" Inherits="ProyectoIndividual.RegistroPersonal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Registros.css" rel="stylesheet" />
    <link href="../Statics/CSS/RegistroPersonal.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container registro-container">

        <!-- ===== REGISTRO INDIVIDUAL ===== -->
        <div class="access-card">

            <div class="access-header">
                <h4>
                    <i class="bi bi-person-vcard-fill"></i>
                    REGISTRO DE PERSONAL
                </h4>
                <span class="header-badge">
                    <i class="bi bi-person-plus"></i>
                    Nuevo registro
                </span>
            </div>

            <div class="card-body p-4">

                <div class="row">

                    <!-- ===== FOTO CON OPCIÓN DE CÁMARA O ARCHIVO ===== -->
                    <div class="col-lg-4 text-center">

                        <div class="photo-container">
                            <div class="photo-title">
                                <i class="bi bi-person-bounding-box me-1"></i> Biometría Facial del Personal
                            </div>

                            <!-- Selector de Modo de Captura -->
                            <div class="btn-group w-100 mb-2" role="group" id="btnGroupModoFoto">
                                <button type="button" class="btn btn-sm btn-military active" id="btnModoMulti" onclick="cambiarModoCaptura('multi');">
                                    <i class="bi bi-camera-reels me-1"></i> 3 Ángulos (Óptimo)
                                </button>
                                <button type="button" class="btn btn-sm btn-military-outline" id="btnModoSimple" onclick="cambiarModoCaptura('simple');">
                                    <i class="bi bi-camera me-1"></i> 1 Foto
                                </button>
                                <button type="button" class="btn btn-sm btn-military-outline" id="btnModoArchivo" onclick="cambiarModoCaptura('archivo');">
                                    <i class="bi bi-folder2-open me-1"></i> Archivo
                                </button>
                            </div>

                            <!-- Barra de Pasos de Enrolamiento Multi-Ángulo -->
                            <div id="enrolStepsBar" class="enrol-steps-bar">
                                <div class="enrol-step-item active" id="stepIndicator1" onclick="seleccionarPasoManual(1);">
                                    <i class="bi bi-person-fill"></i> 1. Frontal
                                </div>
                                <div class="enrol-step-item" id="stepIndicator2" onclick="seleccionarPasoManual(2);">
                                    <i class="bi bi-arrow-left-square-fill"></i> 2. Perfil Izq
                                </div>
                                <div class="enrol-step-item" id="stepIndicator3" onclick="seleccionarPasoManual(3);">
                                    <i class="bi bi-arrow-right-square-fill"></i> 3. Perfil Der
                                </div>
                            </div>

                            <!-- Contenedor Visor de Cámara Web -->
                            <div id="seccionCamaraWeb" class="w-100">
                                <!-- Banner de Instrucción Táctica -->
                                <div id="enrolStepBanner" class="enrol-step-banner">
                                    <i class="bi bi-shield-check text-info"></i>
                                    <span id="enrolStepText">Paso 1/3: Mire de frente al sensor óptico</span>
                                </div>

                                <!-- Selector de Cámara (Integrada / USB) -->
                                <div class="camera-device-bar d-flex align-items-center justify-content-between gap-2 mb-2 p-1 px-2 rounded" style="background: rgba(10, 14, 23, 0.7); border: 1px solid rgba(0, 255, 200, 0.25);">
                                    <div class="d-flex align-items-center gap-2" style="flex: 1; min-width: 180px;">
                                        <i class="bi bi-camera-video text-info"></i>
                                        <select id="cboDispositivosCamaraRegistro" class="form-select form-select-sm" style="background: rgba(15, 23, 42, 0.95); color: #ffffff; border-color: rgba(0, 255, 200, 0.3); font-size: 0.8rem;" onchange="cambiarDispositivoCamaraRegistro(this.value)">
                                            <option value="">🔍 Detectando cámaras (Integrada / USB)...</option>
                                        </select>
                                    </div>
                                    <button type="button" class="btn btn-sm btn-outline-info py-0 px-2" style="font-size: 0.75rem; white-space: nowrap;" onclick="listarDispositivosCamaraRegistro(true)" title="Refrescar lista de cámaras">
                                        <i class="bi bi-arrow-repeat"></i> USB
                                    </button>
                                </div>

                                <div class="camera-stream-wrapper position-relative mb-2">
                                    <video id="videoWebcam" autoplay playsinline class="w-100 rounded border d-none" style="max-height: 220px; object-fit: cover; background: #000; border-color: #00ffc8 !important;"></video>
                                    <div id="cameraReticle" class="camera-reticle d-none">
                                        <div class="reticle-corner top-left"></div>
                                        <div class="reticle-corner top-right"></div>
                                        <div class="reticle-corner bottom-left"></div>
                                        <div class="reticle-corner bottom-right"></div>
                                        <span id="reticleTexto" class="reticle-text">ENFOQUE FACIAL</span>
                                    </div>
                                    <canvas id="canvasCaptura" class="d-none"></canvas>
                                </div>

                                <div class="d-flex flex-wrap gap-2 justify-content-center mb-2">
                                    <button type="button" id="btnIniciarCamara" class="btn btn-sm btn-outline-info" onclick="iniciarCamara();">
                                        <i class="bi bi-power me-1"></i> Encender Sensor
                                    </button>
                                    <button type="button" id="btnCapturarPaso" class="btn btn-sm btn-success d-none" onclick="capturarPasoActual();">
                                        <i class="bi bi-camera-fill me-1"></i> <span id="btnCapturarTexto">Tomar Foto (Paso 1)</span>
                                    </button>
                                    <button type="button" id="btnAsistenteRafaga" class="btn btn-sm btn-outline-warning d-none" onclick="iniciarAsistenteRafaga();">
                                        <i class="bi bi-lightning-charge-fill me-1"></i> Ráfaga Asistida (3 Tomas)
                                    </button>
                                    <button type="button" id="btnReiniciarEnrol" class="btn btn-sm btn-outline-secondary d-none" onclick="reiniciarEnrolamiento();">
                                        <i class="bi bi-arrow-counterclockwise me-1"></i> Reiniciar
                                    </button>
                                    <button type="button" id="btnDetenerCamara" class="btn btn-sm btn-outline-danger d-none" onclick="detenerCamara();">
                                        <i class="bi bi-stop-circle me-1"></i> Apagar
                                    </button>
                                </div>
                                <div id="camaraEstadoTexto" class="small text-muted mb-2">Sensor biométrico apagado. Encienda para iniciar captura.</div>
                            </div>

                            <!-- Miniaturas de Muestras Enroladas (3 Tomas) -->
                            <div id="seccionThumbnails" class="enrol-thumbs-grid mb-2">
                                <div class="enrol-thumb-card active" id="thumbCard1" onclick="seleccionarPasoManual(1);">
                                    <img id="imgThumb1" src="https://placehold.co/100x100/1a1a2e/00ffc8?text=1.+Frontal" alt="Frontal" />
                                    <span class="enrol-thumb-label" id="labelThumb1">1. Frontal</span>
                                </div>
                                <div class="enrol-thumb-card" id="thumbCard2" onclick="seleccionarPasoManual(2);">
                                    <img id="imgThumb2" src="https://placehold.co/100x100/1a1a2e/4dabf7?text=2.+Izq" alt="Perfil Izquierdo" />
                                    <span class="enrol-thumb-label" id="labelThumb2">2. Perfil Izq</span>
                                </div>
                                <div class="enrol-thumb-card" id="thumbCard3" onclick="seleccionarPasoManual(3);">
                                    <img id="imgThumb3" src="https://placehold.co/100x100/1a1a2e/4dabf7?text=3.+Der" alt="Perfil Derecho" />
                                    <span class="enrol-thumb-label" id="labelThumb3">3. Perfil Der</span>
                                </div>
                            </div>

                            <!-- Previsualización de Foto Principal / Perfil Oficial -->
                            <div class="preview-wrapper position-relative w-100 text-center">
                                <asp:Image ID="imgPreview" runat="server"
                                    CssClass="img-fluid rounded border mb-2"
                                    ImageUrl="https://placehold.co/200x200/1a1a2e/00ffc8?text=Foto+Oficial"
                                    ClientIDMode="Static" style="max-height: 140px; object-fit: cover;" />
                                <div id="badgeFotoCapturada" class="badge bg-success position-absolute bottom-0 start-50 translate-middle-x mb-3 d-none">
                                    <i class="bi bi-shield-check me-1"></i> Muestra Lista
                                </div>
                            </div>

                            <!-- Campos Ocultos para Almacenar las Imágenes Base64 -->
                            <asp:HiddenField ID="hfFotoCapturadaBase64" runat="server" ClientIDMode="Static" />
                            <asp:HiddenField ID="hfFotoAnguloIzqBase64" runat="server" ClientIDMode="Static" />
                            <asp:HiddenField ID="hfFotoAnguloDerBase64" runat="server" ClientIDMode="Static" />

                            <!-- Contenedor Subida Tradicional por Archivo (Alternativa) -->
                            <div id="seccionArchivo" class="w-100 mt-2 d-none">
                                <div class="file-upload-wrapper">
                                    <label class="form-label small text-muted d-block text-start">
                                        <i class="bi bi-shield-check me-1"></i> Archivo fotográfico (.jpg, .png):
                                    </label>
                                    <asp:FileUpload ID="fuFoto" runat="server"
                                        CssClass="form-control"
                                        onchange="previewImage(this);"
                                        accept=".jpg,.jpeg,.png" />
                                </div>
                            </div>

                            <small style="color: rgba(255,255,255,0.4); font-size: 0.72rem; display: block; margin-top: 6px;">
                                <i class="bi bi-cpu me-1"></i> El enrolamiento de 3 ángulos optimiza la precisión del clasificador LBPH militar.
                            </small>
                        </div>

                    </div>

                    <!-- ===== DATOS ===== -->
                    <div class="col-lg-8">

                        <div class="row">

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-id-card"></i> Cédula Civil
                                </label>
                                <asp:TextBox ID="txtCedulaCivil" runat="server"
                                    CssClass="form-control"
                                    placeholder="Ej: 1234567890"
                                    MaxLength="20" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-id-card"></i> Cédula Militar
                                </label>
                                <asp:TextBox ID="txtCedulaMilitar" runat="server"
                                    CssClass="form-control"
                                    placeholder="Ej: 123456789"
                                    MaxLength="20" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-person"></i> Nombres
                                </label>
                                <asp:TextBox ID="txtNombres" runat="server"
                                    CssClass="form-control"
                                    placeholder="Ingrese los nombres" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-person"></i> Apellidos
                                </label>
                                <asp:TextBox ID="txtApellidos" runat="server"
                                    CssClass="form-control"
                                    placeholder="Ingrese los apellidos" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-envelope"></i> Correo Electrónico
                                </label>
                                <asp:TextBox ID="txtCorreo" runat="server"
                                    CssClass="form-control"
                                    placeholder="usuario@ejercito.mil.co"
                                    TextMode="Email" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-phone"></i> Teléfono
                                </label>
                                <asp:TextBox ID="txtTelefono" runat="server"
                                    CssClass="form-control"
                                    placeholder="Ej: 3216549870"
                                    MaxLength="15" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-building"></i> Unidad
                                </label>
                                <asp:DropDownList ID="ddlUnidad" runat="server"
                                    CssClass="form-select">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-person-badge"></i> Tipo Personal
                                </label>
                                <asp:DropDownList ID="ddlTipo" runat="server"
                                    CssClass="form-select"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label">
                                    <i class="bi bi-star"></i> Rango
                                </label>
                                <asp:DropDownList ID="ddlRango" runat="server"
                                    CssClass="form-select">
                                </asp:DropDownList>
                            </div>

                        </div>

                        <div class="d-grid gap-2 d-md-flex justify-content-md-end mt-3">
                            <asp:Button ID="btnGuardar" runat="server"
                                Text="Guardar Personal"
                                CssClass="btn btn-military"
                                OnClick="btnGuardar_Click" />
                        </div>

                        <asp:Label ID="lblMensaje" runat="server"
                            CssClass="text-center d-block mt-3"
                            Style="color: rgba(255,255,255,0.6); font-size: 0.9rem;">
                        </asp:Label>

                    </div>

                </div>

            </div>

        </div>

        <!-- ===== CARGA MASIVA ===== -->
        <div class="access-card">

            <div class="access-header">
                <h4>
                    <i class="bi bi-file-earmark-excel-fill"></i>
                    CARGA MASIVA DE PERSONAL
                </h4>
                <span class="header-badge">
                    <i class="bi bi-upload"></i>
                    Importar desde Excel
                </span>
            </div>

            <div class="card-body p-4">

                <!-- ===== ALERTA ESTRUCTURA ===== -->
                <div class="custom-alert">
                    <h6><i class="bi bi-info-circle me-2"></i>Estructura requerida del archivo</h6>
                    <code>
                        CedulaCivil | CedulaMilitar | Nombres | Apellidos | Correo | Telefono | IdUnidad | IdTipoPersonal | IdRango | CodigoAcceso
                    </code>
                    <br />
                    <asp:LinkButton ID="btnPlantilla" runat="server"
                        CssClass="btn btn-military-outline mt-3"
                        OnClick="btnPlantilla_Click">
                        <i class="bi bi-download me-2"></i>
                        Descargar Plantilla
                    </asp:LinkButton>
                </div>

                <!-- ===== SUBIR ARCHIVO ===== -->
                <div class="row align-items-end">
                    <div class="col-md-8 mb-3">
                        <label class="form-label">
                            <i class="bi bi-file-excel me-1"></i> Seleccionar archivo
                        </label>
                        <asp:FileUpload ID="fuExcel" runat="server"
                            CssClass="form-control"
                            Accept=".xlsx" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <asp:Button ID="btnCargar" runat="server"
                            Text="Procesar Archivo"
                            CssClass="btn btn-military w-100"
                            OnClick="btnCargar_Click" />
                    </div>
                </div>

                <!-- ===== MENSAJES DE RESULTADO ===== -->
                <asp:Panel ID="pnlError" runat="server"
                    Visible="false"
                    CssClass="mt-4">
                    <div class="alert-military-danger">
                        <strong><i class="bi bi-exclamation-triangle-fill me-2"></i>Lote cancelado</strong>
                        <pre style="margin: 0; white-space: pre-wrap; margin-top: 8px; color: #ff6b6b;">
                            <asp:Literal ID="litError" runat="server" />
                        </pre>
                    </div>
                </asp:Panel>

                <asp:Panel ID="pnlExito" runat="server"
                    Visible="false"
                    CssClass="mt-4">
                    <div class="alert-military-success">
                        <strong><i class="bi bi-check-circle-fill me-2"></i>Éxito</strong>
                        <div style="margin-top: 8px;">
                            <asp:Literal ID="litExito" runat="server" />
                        </div>
                    </div>
                </asp:Panel>

            </div>

        </div>

    </div>

    <!-- ===== SCRIPTS ASISTENTE BIOMÉTRICO MULTI-ÁNGULO ===== -->
    <script type="text/javascript">
        let streamCamara = null;
        let modoCapturaActual = 'multi'; // 'multi' | 'simple' | 'archivo'
        let pasoEnrolamiento = 1; // 1: Frontal, 2: Izquierda, 3: Derecha
        let muestrasEnroladas = {
            1: null, // Frontal
            2: null, // Perfil Izq
            3: null  // Perfil Der
        };
        let audioCtx = null;
        let selectedDeviceIdRegistro = localStorage.getItem('batallon_preferred_camera_id') || '';

        async function listarDispositivosCamaraRegistro(notificar = false) {
            const cbo = document.getElementById('cboDispositivosCamaraRegistro');
            if (!navigator.mediaDevices || !navigator.mediaDevices.enumerateDevices) {
                if (cbo) cbo.innerHTML = '<option value="">WebRTC no compatible</option>';
                return;
            }
            try {
                const devices = await navigator.mediaDevices.enumerateDevices();
                const videoDevices = devices.filter(d => d.kind === 'videoinput');
                if (!cbo) return;
                cbo.innerHTML = '';
                if (videoDevices.length === 0) {
                    cbo.innerHTML = '<option value="">⚠️ No se detectaron cámaras</option>';
                    return;
                }
                let encontrada = false;
                videoDevices.forEach((device, index) => {
                    const opt = document.createElement('option');
                    opt.value = device.deviceId;
                    const l = (device.label || '').toLowerCase();
                    let prefix = '🎥 ';
                    if (l.includes('usb') || l.includes('external') || l.includes('droidcam') || l.includes('obs') || l.includes('logitech') || l.includes('c92')) prefix = '📷 USB: ';
                    else if (l.includes('integrated') || l.includes('integrada') || l.includes('built-in') || l.includes('front') || l.includes('internal')) prefix = '💻 Integrada: ';
                    opt.textContent = prefix + (device.label || `Cámara ${index + 1}`);
                    if (device.deviceId === selectedDeviceIdRegistro) {
                        opt.selected = true;
                        encontrada = true;
                    }
                    cbo.appendChild(opt);
                });
                if (!encontrada && videoDevices.length > 0) {
                    selectedDeviceIdRegistro = videoDevices[0].deviceId;
                    cbo.value = selectedDeviceIdRegistro;
                }
                if (notificar && typeof Swal !== 'undefined') {
                    Swal.fire({
                        toast: true,
                        position: 'top-end',
                        showConfirmButton: false,
                        timer: 2000,
                        background: '#0a0e17',
                        color: '#ffffff',
                        icon: 'info',
                        title: `Detectadas ${videoDevices.length} cámara(s)`
                    });
                }
            } catch (e) {
                console.error('Error listando cámaras en registro:', e);
            }
        }

        function cambiarDispositivoCamaraRegistro(deviceId) {
            if (!deviceId) return;
            selectedDeviceIdRegistro = deviceId;
            localStorage.setItem('batallon_preferred_camera_id', deviceId);
            if (streamCamara) {
                iniciarCamara();
            }
        }

        function emitirBeep(frecuencia = 880, duracionMs = 120) {
            try {
                if (!audioCtx) audioCtx = new (window.AudioContext || window.webkitAudioContext)();
                if (audioCtx.state === 'suspended') audioCtx.resume();
                const osc = audioCtx.createOscillator();
                const gain = audioCtx.createGain();
                osc.type = 'sine';
                osc.frequency.setValueAtTime(frecuencia, audioCtx.currentTime);
                gain.gain.setValueAtTime(0.08, audioCtx.currentTime);
                gain.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + (duracionMs / 1000));
                osc.connect(gain);
                gain.connect(audioCtx.destination);
                osc.start();
                osc.stop(audioCtx.currentTime + (duracionMs / 1000));
            } catch (e) { }
        }

        function cambiarModoCaptura(modo) {
            modoCapturaActual = modo;
            const btnMulti = document.getElementById('btnModoMulti');
            const btnSimple = document.getElementById('btnModoSimple');
            const btnArchivo = document.getElementById('btnModoArchivo');
            const seccionCamara = document.getElementById('seccionCamaraWeb');
            const seccionArchivo = document.getElementById('seccionArchivo');
            const stepsBar = document.getElementById('enrolStepsBar');
            const banner = document.getElementById('enrolStepBanner');
            const thumbsGrid = document.getElementById('seccionThumbnails');
            const btnRafaga = document.getElementById('btnAsistenteRafaga');

            // Reset buttons
            [btnMulti, btnSimple, btnArchivo].forEach(b => {
                if (b) {
                    b.classList.remove('active', 'btn-military');
                    b.classList.add('btn-military-outline');
                }
            });

            if (modo === 'multi') {
                if (btnMulti) {
                    btnMulti.classList.add('active', 'btn-military');
                    btnMulti.classList.remove('btn-military-outline');
                }
                if (seccionCamara) seccionCamara.classList.remove('d-none');
                if (seccionArchivo) seccionArchivo.classList.add('d-none');
                if (stepsBar) stepsBar.classList.remove('d-none');
                if (banner) banner.classList.remove('d-none');
                if (thumbsGrid) thumbsGrid.classList.remove('d-none');
                if (btnRafaga && streamCamara) btnRafaga.classList.remove('d-none');
                actualizarInstruccionPaso(pasoEnrolamiento);
            } else if (modo === 'simple') {
                if (btnSimple) {
                    btnSimple.classList.add('active', 'btn-military');
                    btnSimple.classList.remove('btn-military-outline');
                }
                if (seccionCamara) seccionCamara.classList.remove('d-none');
                if (seccionArchivo) seccionArchivo.classList.add('d-none');
                if (stepsBar) stepsBar.classList.add('d-none');
                if (banner) banner.classList.add('d-none');
                if (thumbsGrid) thumbsGrid.classList.add('d-none');
                if (btnRafaga) btnRafaga.classList.add('d-none');
                const btnCapturarTxt = document.getElementById('btnCapturarTexto');
                if (btnCapturarTxt) btnCapturarTxt.innerText = 'Tomar Foto';
            } else {
                if (btnArchivo) {
                    btnArchivo.classList.add('active', 'btn-military');
                    btnArchivo.classList.remove('btn-military-outline');
                }
                if (seccionCamara) seccionCamara.classList.add('d-none');
                if (seccionArchivo) seccionArchivo.classList.remove('d-none');
                detenerCamara();
            }
        }

        async function iniciarCamara() {
            const video = document.getElementById('videoWebcam');
            const reticle = document.getElementById('cameraReticle');
            const btnIniciar = document.getElementById('btnIniciarCamara');
            const btnCapturar = document.getElementById('btnCapturarPaso');
            const btnRafaga = document.getElementById('btnAsistenteRafaga');
            const btnReiniciar = document.getElementById('btnReiniciarEnrol');
            const btnDetener = document.getElementById('btnDetenerCamara');
            const textoEstado = document.getElementById('camaraEstadoTexto');

            try {
                if (textoEstado) textoEstado.innerText = 'Conectando al sensor óptico...';

                // Detener stream previo si existiera
                if (streamCamara) {
                    try {
                        streamCamara.getTracks().forEach(t => t.stop());
                    } catch (e) { }
                    streamCamara = null;
                }

                const videoConstraints = {
                    width: { ideal: 640 },
                    height: { ideal: 480 }
                };

                if (selectedDeviceIdRegistro) {
                    videoConstraints.deviceId = { exact: selectedDeviceIdRegistro };
                } else {
                    videoConstraints.facingMode = 'user';
                }

                streamCamara = await navigator.mediaDevices.getUserMedia({
                    video: videoConstraints,
                    audio: false
                });

                const videoTrack = streamCamara.getVideoTracks()[0];
                if (videoTrack) {
                    const settings = videoTrack.getSettings ? videoTrack.getSettings() : null;
                    if (settings && settings.deviceId) {
                        selectedDeviceIdRegistro = settings.deviceId;
                        localStorage.setItem('batallon_preferred_camera_id', selectedDeviceIdRegistro);
                    }
                }

                // Refrescar nombres reales una vez concedido permiso
                listarDispositivosCamaraRegistro(false);

                if (video) {
                    video.srcObject = streamCamara;
                    video.classList.remove('d-none');
                }
                if (reticle) reticle.classList.remove('d-none');

                if (btnIniciar) btnIniciar.classList.add('d-none');
                if (btnCapturar) btnCapturar.classList.remove('d-none');
                if (btnDetener) btnDetener.classList.remove('d-none');
                if (btnReiniciar) btnReiniciar.classList.remove('d-none');
                if (modoCapturaActual === 'multi' && btnRafaga) btnRafaga.classList.remove('d-none');

                actualizarInstruccionPaso(pasoEnrolamiento);
                emitirBeep(920, 80);
            } catch (err) {
                console.error('Error al encender sensor:', err);
                if (textoEstado) textoEstado.innerText = '❌ No se pudo acceder a la cámara: ' + (err.message || 'Permiso denegado');
            }
        }

        function actualizarInstruccionPaso(paso) {
            const bannerTxt = document.getElementById('enrolStepText');
            const reticleTxt = document.getElementById('reticleTexto');
            const btnCapturarTxt = document.getElementById('btnCapturarTexto');
            const textoEstado = document.getElementById('camaraEstadoTexto');

            // Actualizar indicadores visuales de pasos
            for (let i = 1; i <= 3; i++) {
                const el = document.getElementById('stepIndicator' + i);
                const thumb = document.getElementById('thumbCard' + i);
                if (el) {
                    el.classList.remove('active');
                    if (muestrasEnroladas[i]) el.classList.add('completed');
                    if (i === paso) el.classList.add('active');
                }
                if (thumb) {
                    thumb.classList.remove('active');
                    if (i === paso) thumb.classList.add('active');
                }
            }

            if (modoCapturaActual === 'simple') {
                if (btnCapturarTxt) btnCapturarTxt.innerText = 'Tomar Foto';
                if (textoEstado) textoEstado.innerText = '🟢 Sensor activo. Centre el rostro y presione Tomar Foto.';
                return;
            }

            if (paso === 1) {
                if (bannerTxt) bannerTxt.innerHTML = '<strong>Paso 1/3:</strong> Mire directamente al sensor (Posición Frontal)';
                if (reticleTxt) reticleTxt.innerText = '1. ENFOQUE FRONTAL';
                if (btnCapturarTxt) btnCapturarTxt.innerText = 'Capturar Frontal (1/3)';
                if (textoEstado) textoEstado.innerText = '🟢 Enrolamiento: Tome la foto frontal del personal.';
            } else if (paso === 2) {
                if (bannerTxt) bannerTxt.innerHTML = '<strong>Paso 2/3:</strong> Gire levemente la cabeza a la IZQUIERDA (~15°)';
                if (reticleTxt) reticleTxt.innerText = '2. PERFIL IZQUIERDO';
                if (btnCapturarTxt) btnCapturarTxt.innerText = 'Capturar Perfil Izq (2/3)';
                if (textoEstado) textoEstado.innerText = '🟢 Enrolamiento: Incline levemente la mirada a la izquierda.';
            } else if (paso === 3) {
                if (bannerTxt) bannerTxt.innerHTML = '<strong>Paso 3/3:</strong> Gire levemente la cabeza a la DERECHA (~15°)';
                if (reticleTxt) reticleTxt.innerText = '3. PERFIL DERECHO';
                if (btnCapturarTxt) btnCapturarTxt.innerText = 'Capturar Perfil Der (3/3)';
                if (textoEstado) textoEstado.innerText = '🟢 Enrolamiento: Incline levemente la mirada a la derecha.';
            }
        }

        function seleccionarPasoManual(paso) {
            pasoEnrolamiento = paso;
            actualizarInstruccionPaso(paso);
        }

        function capturarFrameActual() {
            const video = document.getElementById('videoWebcam');
            const canvas = document.getElementById('canvasCaptura');
            if (!video || !streamCamara) return null;

            let w = video.videoWidth || 640;
            let h = video.videoHeight || 480;

            const maxDim = 800;
            if (w > maxDim || h > maxDim) {
                if (w > h) {
                    h = Math.round((h * maxDim) / w);
                    w = maxDim;
                } else {
                    w = Math.round((w * maxDim) / h);
                    h = maxDim;
                }
            }

            canvas.width = w;
            canvas.height = h;

            const ctx = canvas.getContext('2d');
            ctx.drawImage(video, 0, 0, w, h);
            return canvas.toDataURL('image/jpeg', 0.90);
        }

        function capturarPasoActual() {
            const dataUrl = capturarFrameActual();
            if (!dataUrl) return;

            emitirBeep(1200, 150);

            if (modoCapturaActual === 'simple') {
                muestrasEnroladas[1] = dataUrl;
                document.getElementById('hfFotoCapturadaBase64').value = dataUrl;
                const imgPrev = document.getElementById('imgPreview');
                if (imgPrev) imgPrev.src = dataUrl;
                const badge = document.getElementById('badgeFotoCapturada');
                if (badge) badge.classList.remove('d-none');
                detenerCamara(false);
                document.getElementById('camaraEstadoTexto').innerText = '✅ Fotografía capturada exitosamente.';
                return;
            }

            // Modo Multi-Ángulo
            muestrasEnroladas[pasoEnrolamiento] = dataUrl;

            // Actualizar miniatura correspondiente
            const imgThumb = document.getElementById('imgThumb' + pasoEnrolamiento);
            const thumbCard = document.getElementById('thumbCard' + pasoEnrolamiento);
            if (imgThumb) imgThumb.src = dataUrl;
            if (thumbCard) thumbCard.classList.add('captured');

            // Asignar al HiddenField correspondiente
            if (pasoEnrolamiento === 1) {
                document.getElementById('hfFotoCapturadaBase64').value = dataUrl;
                const imgPrev = document.getElementById('imgPreview');
                if (imgPrev) imgPrev.src = dataUrl;
            } else if (pasoEnrolamiento === 2) {
                document.getElementById('hfFotoAnguloIzqBase64').value = dataUrl;
            } else if (pasoEnrolamiento === 3) {
                document.getElementById('hfFotoAnguloDerBase64').value = dataUrl;
            }

            // Si se completaron las 3 tomas
            if (muestrasEnroladas[1] && muestrasEnroladas[2] && muestrasEnroladas[3]) {
                const badge = document.getElementById('badgeFotoCapturada');
                if (badge) {
                    badge.innerHTML = '<i class="bi bi-shield-fill-check me-1"></i> 3 Ángulos Enrolados';
                    badge.classList.remove('d-none');
                }
                document.getElementById('camaraEstadoTexto').innerText = '✅ Enrolamiento multi-ángulo completo (3/3 muestras listas para entrenar).';
                actualizarInstruccionPaso(pasoEnrolamiento);
                emitirBeep(1500, 300);
            } else {
                // Avanzar al siguiente paso pendiente
                if (pasoEnrolamiento === 1) pasoEnrolamiento = 2;
                else if (pasoEnrolamiento === 2) pasoEnrolamiento = 3;
                actualizarInstruccionPaso(pasoEnrolamiento);
            }
        }

        async function iniciarAsistenteRafaga() {
            if (!streamCamara) return;
            const btnRafaga = document.getElementById('btnAsistenteRafaga');
            const btnCapturar = document.getElementById('btnCapturarPaso');
            if (btnRafaga) btnRafaga.disabled = true;
            if (btnCapturar) btnCapturar.disabled = true;

            const estado = document.getElementById('camaraEstadoTexto');

            for (let paso = 1; paso <= 3; paso++) {
                pasoEnrolamiento = paso;
                actualizarInstruccionPaso(paso);

                for (let cuenta = 2; cuenta >= 1; cuenta--) {
                    if (estado) estado.innerText = `⏳ Ráfaga asistida: Prepárese para toma ${paso}/3 en ${cuenta}s...`;
                    emitirBeep(700, 60);
                    await new Promise(r => setTimeout(r, 900));
                }

                capturarPasoActual();
                await new Promise(r => setTimeout(r, 600));
            }

            if (btnRafaga) btnRafaga.disabled = false;
            if (btnCapturar) btnCapturar.disabled = false;
        }

        function reiniciarEnrolamiento() {
            muestrasEnroladas = { 1: null, 2: null, 3: null };
            pasoEnrolamiento = 1;

            ['hfFotoCapturadaBase64', 'hfFotoAnguloIzqBase64', 'hfFotoAnguloDerBase64'].forEach(id => {
                const el = document.getElementById(id);
                if (el) el.value = '';
            });

            const imgPrev = document.getElementById('imgPreview');
            if (imgPrev) imgPrev.src = 'https://placehold.co/200x200/1a1a2e/00ffc8?text=Foto+Oficial';

            const badge = document.getElementById('badgeFotoCapturada');
            if (badge) badge.classList.add('d-none');

            for (let i = 1; i <= 3; i++) {
                const thumb = document.getElementById('imgThumb' + i);
                const card = document.getElementById('thumbCard' + i);
                const step = document.getElementById('stepIndicator' + i);
                if (thumb) thumb.src = `https://placehold.co/100x100/1a1a2e/${i === 1 ? '00ffc8' : '4dabf7'}?text=${i}.+${i === 1 ? 'Frontal' : (i === 2 ? 'Izq' : 'Der')}`;
                if (card) card.classList.remove('captured');
                if (step) step.classList.remove('completed');
            }

            actualizarInstruccionPaso(1);
        }

        function detenerCamara(limpiarEstado = true) {
            if (streamCamara) {
                streamCamara.getTracks().forEach(t => t.stop());
                streamCamara = null;
            }

            const video = document.getElementById('videoWebcam');
            if (video) {
                video.srcObject = null;
                video.classList.add('d-none');
            }

            const reticle = document.getElementById('cameraReticle');
            if (reticle) reticle.classList.add('d-none');

            const btnIniciar = document.getElementById('btnIniciarCamara');
            const btnCapturar = document.getElementById('btnCapturarPaso');
            const btnRafaga = document.getElementById('btnAsistenteRafaga');
            const btnDetener = document.getElementById('btnDetenerCamara');

            if (btnIniciar) btnIniciar.classList.remove('d-none');
            if (btnCapturar) btnCapturar.classList.add('d-none');
            if (btnRafaga) btnRafaga.classList.add('d-none');
            if (btnDetener) btnDetener.classList.add('d-none');

            if (limpiarEstado) {
                const estado = document.getElementById('camaraEstadoTexto');
                if (estado) estado.innerText = 'Sensor biométrico apagado.';
            }
        }

        // ===== PREVISUALIZAR IMAGEN DESDE ARCHIVO =====
        function previewImage(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();
                reader.onload = function (e) {
                    let img = document.getElementById('imgPreview');
                    if (img) img.src = e.target.result;
                    let hf = document.getElementById('hfFotoCapturadaBase64');
                    if (hf) hf.value = e.target.result;
                    let badge = document.getElementById('badgeFotoCapturada');
                    if (badge) {
                        badge.innerHTML = '<i class="bi bi-file-earmark-image me-1"></i> Foto de Archivo Cargada';
                        badge.className = 'badge bg-info text-dark position-absolute bottom-0 start-50 translate-middle-x mb-3';
                        badge.classList.remove('d-none');
                    }
                };
                reader.readAsDataURL(input.files[0]);
            }
        }

        // ===== INICIALIZACIÓN =====
        document.addEventListener('DOMContentLoaded', function () {
            let telefono = document.getElementById('<%= txtTelefono.ClientID %>');
            if (telefono) {
                telefono.addEventListener('input', function () {
                    this.value = this.value.replace(/[^0-9]/g, '');
                });
            }

            // Restaurar estado visual si ya había foto capturada
            let hfFoto = document.getElementById('hfFotoCapturadaBase64');
            let imgPreview = document.getElementById('imgPreview');
            let badge = document.getElementById('badgeFotoCapturada');
            if (hfFoto && hfFoto.value && hfFoto.value.startsWith('data:image')) {
                if (imgPreview) imgPreview.src = hfFoto.value;
                if (badge) badge.classList.remove('d-none');
            }

            // Listar cámaras disponibles (Integrada / USB)
            listarDispositivosCamaraRegistro(false);

            // Escuchar cambios en caliente de cámaras USB
            if (navigator.mediaDevices && navigator.mediaDevices.addEventListener) {
                navigator.mediaDevices.addEventListener('devicechange', function () {
                    listarDispositivosCamaraRegistro(true);
                });
            }
        });

        console.log('📋 Registro Personal - Asistente Biométrico Multi-Ángulo Activo');
    </script>
</asp:Content>