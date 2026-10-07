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
                                <i class="bi bi-camera-fill me-1"></i> Fotografía del Personal / Visitante
                            </div>

                            <!-- Selector de Modo de Captura -->
                            <div class="btn-group w-100 mb-3" role="group" id="btnGroupModoFoto">
                                <button type="button" class="btn btn-sm btn-military active" id="btnModoCamara" onclick="cambiarModoFoto('camara');">
                                    <i class="bi bi-webcam me-1"></i> Cámara Web
                                </button>
                                <button type="button" class="btn btn-sm btn-military-outline" id="btnModoArchivo" onclick="cambiarModoFoto('archivo');">
                                    <i class="bi bi-folder2-open me-1"></i> Subir Archivo
                                </button>
                            </div>

                            <!-- Contenedor Visor de Cámara Web -->
                            <div id="seccionCamaraWeb" class="w-100">
                                <div class="camera-stream-wrapper position-relative mb-2">
                                    <video id="videoWebcam" autoplay playsinline class="w-100 rounded border d-none" style="max-height: 220px; object-fit: cover; background: #000; border-color: #00ffc8 !important;"></video>
                                    <div id="cameraReticle" class="camera-reticle d-none">
                                        <div class="reticle-corner top-left"></div>
                                        <div class="reticle-corner top-right"></div>
                                        <div class="reticle-corner bottom-left"></div>
                                        <div class="reticle-corner bottom-right"></div>
                                        <span class="reticle-text">ENFOQUE FACIAL</span>
                                    </div>
                                    <canvas id="canvasCaptura" class="d-none"></canvas>
                                </div>

                                <div class="d-flex flex-wrap gap-2 justify-content-center mb-2">
                                    <button type="button" id="btnIniciarCamara" class="btn btn-sm btn-outline-info" onclick="iniciarCamara();">
                                        <i class="bi bi-power me-1"></i> Encender Cámara
                                    </button>
                                    <button type="button" id="btnCapturarFoto" class="btn btn-sm btn-success d-none" onclick="capturarFotoCamara();">
                                        <i class="bi bi-camera me-1"></i> Tomar Foto
                                    </button>
                                    <button type="button" id="btnRetomarFoto" class="btn btn-sm btn-warning d-none" onclick="retomarFoto();">
                                        <i class="bi bi-arrow-repeat me-1"></i> Repetir Foto
                                    </button>
                                    <button type="button" id="btnDetenerCamara" class="btn btn-sm btn-outline-danger d-none" onclick="detenerCamara();">
                                        <i class="bi bi-stop-circle me-1"></i> Apagar
                                    </button>
                                </div>
                                <div id="camaraEstadoTexto" class="small text-muted mb-2">Cámara apagada. Haga clic en Encender Cámara para capturar en vivo.</div>
                            </div>

                            <!-- Previsualización de Foto (Resultado de Cámara o Archivo) -->
                            <div class="preview-wrapper position-relative">
                                <asp:Image ID="imgPreview" runat="server"
                                    CssClass="img-fluid rounded border mb-2"
                                    ImageUrl="https://placehold.co/200x200/1a1a2e/00ffc8?text=Sin+Foto"
                                    ClientIDMode="Static" />
                                <div id="badgeFotoCapturada" class="badge bg-success position-absolute bottom-0 start-50 translate-middle-x mb-3 d-none">
                                    <i class="bi bi-check-circle me-1"></i> Foto Capturada
                                </div>
                            </div>

                            <!-- Campo Oculto para Almacenar la Imagen Base64 de la Cámara -->
                            <asp:HiddenField ID="hfFotoCapturadaBase64" runat="server" ClientIDMode="Static" />

                            <!-- Contenedor Subida Tradicional por Archivo (Alternativa) -->
                            <div id="seccionArchivo" class="w-100 mt-2 d-none">
                                <div class="file-upload-wrapper">
                                    <label class="form-label small text-muted d-block text-start">
                                        <i class="bi bi-shield-check me-1"></i> Solo archivos de imagen confiables (.jpg, .png):
                                    </label>
                                    <asp:FileUpload ID="fuFoto" runat="server"
                                        CssClass="form-control"
                                        onchange="previewImage(this);"
                                        accept=".jpg,.jpeg,.png" />
                                </div>
                            </div>

                            <small style="color: rgba(255,255,255,0.3); font-size: 0.72rem; display: block; margin-top: 8px;">
                                <i class="bi bi-shield-lock me-1"></i> La captura directa desde cámara previene la carga de ficheros maliciosos.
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

    <!-- ===== SCRIPTS ===== -->
    <script type="text/javascript">
        let streamCamara = null;

        function cambiarModoFoto(modo) {
            const btnCamara = document.getElementById('btnModoCamara');
            const btnArchivo = document.getElementById('btnModoArchivo');
            const seccionCamara = document.getElementById('seccionCamaraWeb');
            const seccionArchivo = document.getElementById('seccionArchivo');

            if (modo === 'camara') {
                btnCamara.classList.add('active');
                btnCamara.classList.remove('btn-military-outline');
                btnCamara.classList.add('btn-military');

                btnArchivo.classList.remove('active');
                btnArchivo.classList.remove('btn-military');
                btnArchivo.classList.add('btn-military-outline');

                seccionCamara.classList.remove('d-none');
                seccionArchivo.classList.add('d-none');
            } else {
                btnArchivo.classList.add('active');
                btnArchivo.classList.remove('btn-military-outline');
                btnArchivo.classList.add('btn-military');

                btnCamara.classList.remove('active');
                btnCamara.classList.remove('btn-military');
                btnCamara.classList.add('btn-military-outline');

                seccionArchivo.classList.remove('d-none');
                seccionCamara.classList.add('d-none');

                detenerCamara();
            }
        }

        async function iniciarCamara() {
            const video = document.getElementById('videoWebcam');
            const reticle = document.getElementById('cameraReticle');
            const btnIniciar = document.getElementById('btnIniciarCamara');
            const btnCapturar = document.getElementById('btnCapturarFoto');
            const btnDetener = document.getElementById('btnDetenerCamara');
            const btnRetomar = document.getElementById('btnRetomarFoto');
            const textoEstado = document.getElementById('camaraEstadoTexto');

            try {
                if (textoEstado) textoEstado.innerText = 'Accediendo a la cámara del dispositivo...';

                streamCamara = await navigator.mediaDevices.getUserMedia({
                    video: {
                        width: { ideal: 640 },
                        height: { ideal: 480 },
                        facingMode: 'user'
                    },
                    audio: false
                });

                if (video) {
                    video.srcObject = streamCamara;
                    video.classList.remove('d-none');
                }
                if (reticle) reticle.classList.remove('d-none');

                if (btnIniciar) btnIniciar.classList.add('d-none');
                if (btnCapturar) btnCapturar.classList.remove('d-none');
                if (btnDetener) btnDetener.classList.remove('d-none');
                if (btnRetomar) btnRetomar.classList.add('d-none');

                if (textoEstado) textoEstado.innerText = '🟢 Cámara activa. Centre el rostro en la retícula y presione "Tomar Foto".';
            } catch (err) {
                console.error('Error al encender cámara:', err);
                if (textoEstado) textoEstado.innerText = '❌ No se pudo acceder a la cámara: ' + (err.message || 'Permiso denegado');
            }
        }

        function capturarFotoCamara() {
            const video = document.getElementById('videoWebcam');
            const canvas = document.getElementById('canvasCaptura');
            const imgPreview = document.getElementById('imgPreview');
            const hfFoto = document.getElementById('hfFotoCapturadaBase64');
            const reticle = document.getElementById('cameraReticle');
            const btnCapturar = document.getElementById('btnCapturarFoto');
            const btnRetomar = document.getElementById('btnRetomarFoto');
            const badge = document.getElementById('badgeFotoCapturada');
            const textoEstado = document.getElementById('camaraEstadoTexto');

            if (!video || !streamCamara) return;

            const w = video.videoWidth || 640;
            const h = video.videoHeight || 480;
            canvas.width = w;
            canvas.height = h;

            const ctx = canvas.getContext('2d');
            ctx.drawImage(video, 0, 0, w, h);

            const dataUrl = canvas.toDataURL('image/jpeg', 0.92);
            if (imgPreview) {
                imgPreview.src = dataUrl;
            }
            if (hfFoto) {
                hfFoto.value = dataUrl;
            }

            if (badge) badge.classList.remove('d-none');

            detenerCamara(false);
            video.classList.add('d-none');
            if (reticle) reticle.classList.add('d-none');

            if (btnCapturar) btnCapturar.classList.add('d-none');
            if (btnRetomar) btnRetomar.classList.remove('d-none');

            if (textoEstado) textoEstado.innerText = '✅ Fotografía capturada con éxito y vinculada al registro.';
        }

        function retomarFoto() {
            const badge = document.getElementById('badgeFotoCapturada');
            if (badge) badge.classList.add('d-none');
            iniciarCamara();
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
            const btnCapturar = document.getElementById('btnCapturarFoto');
            const btnDetener = document.getElementById('btnDetenerCamara');
            const btnRetomar = document.getElementById('btnRetomarFoto');
            const textoEstado = document.getElementById('camaraEstadoTexto');

            if (btnIniciar) btnIniciar.classList.remove('d-none');
            if (btnCapturar) btnCapturar.classList.add('d-none');
            if (btnDetener) btnDetener.classList.add('d-none');

            if (limpiarEstado && textoEstado) {
                textoEstado.innerText = 'Cámara apagada.';
            }
        }

        // ===== CAMBIAR ENTRE MODO CÁMARA Y MODO SUBIR ARCHIVO =====
        function cambiarModoFoto(modo) {
            const seccionCamara = document.getElementById('seccionCamaraWeb');
            const seccionArchivo = document.getElementById('seccionArchivo');
            const btnCamara = document.getElementById('btnModoCamara');
            const btnArchivo = document.getElementById('btnModoArchivo');

            if (modo === 'camara') {
                if (seccionCamara) seccionCamara.classList.remove('d-none');
                if (seccionArchivo) seccionArchivo.classList.add('d-none');
                if (btnCamara) {
                    btnCamara.classList.add('btn-military', 'active');
                    btnCamara.classList.remove('btn-military-outline');
                }
                if (btnArchivo) {
                    btnArchivo.classList.add('btn-military-outline');
                    btnArchivo.classList.remove('btn-military', 'active');
                }
            } else {
                detenerCamara(true);
                if (seccionCamara) seccionCamara.classList.add('d-none');
                if (seccionArchivo) seccionArchivo.classList.remove('d-none');
                if (btnArchivo) {
                    btnArchivo.classList.add('btn-military', 'active');
                    btnArchivo.classList.remove('btn-military-outline');
                }
                if (btnCamara) {
                    btnCamara.classList.add('btn-military-outline');
                    btnCamara.classList.remove('btn-military', 'active');
                }
            }
        }

        // ===== PREVISUALIZAR IMAGEN DESDE ARCHIVO =====
        function previewImage(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();
                reader.onload = function (e) {
                    let img = document.getElementById('imgPreview');
                    if (img) {
                        img.src = e.target.result;
                    }
                    let hf = document.getElementById('hfFotoCapturadaBase64');
                    if (hf) {
                        hf.value = e.target.result;
                    }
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

        // ===== VALIDACIÓN DE TELÉFONO (SOLO NÚMEROS) =====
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
        });

        console.log('📋 Registro Personal - Batallón de Drones');
    </script>

</asp:Content>