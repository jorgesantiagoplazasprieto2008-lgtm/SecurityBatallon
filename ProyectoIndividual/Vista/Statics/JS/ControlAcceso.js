// ========================================================
// CONTROL DE ACCESO MILITAR - SISTEMA BIOMÉTRICO WEBRTC
// Batallón de Drones • Módulo Táctico
// ========================================================

// ===== VARIABLES GLOBALES =====
let stream = null;
let ultimaCapturaBase64 = null;
let selectedCameraDeviceId = localStorage.getItem('batallon_preferred_camera_id') || '';

// ===== CLASIFICAR Y GESTIONAR TIPO DE CÁMARA (INTEGRADA vs USB) =====
function clasificarTipoCamara(label) {
    const l = (label || '').toLowerCase();
    if (l.includes('usb') || l.includes('external') || l.includes('droidcam') || l.includes('obs') || l.includes('c92') || l.includes('logitech') || l.includes('brio')) {
        return { tipo: 'USB / Externa', icono: '📷', badge: 'Externa (USB)' };
    }
    if (l.includes('integrated') || l.includes('integrada') || l.includes('built-in') || l.includes('internal') || l.includes('front') || l.includes('facetime')) {
        return { tipo: 'Integrada', icono: '💻', badge: 'Integrada (Laptop)' };
    }
    return { tipo: 'Sensor', icono: '🎥', badge: 'Sensor Óptico' };
}

function actualizarBadgeCamara(label) {
    const badge = document.getElementById('badgeTipoCamara');
    if (!badge) return;
    const info = clasificarTipoCamara(label);
    badge.textContent = info.badge;
    if (info.tipo.includes('USB')) {
        badge.style.background = 'rgba(56, 189, 248, 0.2)';
        badge.style.color = '#38bdf8';
        badge.style.borderColor = 'rgba(56, 189, 248, 0.4)';
    } else {
        badge.style.background = 'rgba(0, 255, 200, 0.15)';
        badge.style.color = '#00ffc8';
        badge.style.borderColor = 'rgba(0, 255, 200, 0.3)';
    }
}

async function listarDispositivosCamara(notificar = false) {
    const cbo = document.getElementById('cboDispositivosCamara');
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
            actualizarBadgeCamara('');
            return;
        }

        let encontradaPrevia = false;
        videoDevices.forEach((device, index) => {
            const opt = document.createElement('option');
            opt.value = device.deviceId;

            const clasif = clasificarTipoCamara(device.label);
            const nombre = device.label || `Cámara ${index + 1}`;
            opt.textContent = `${clasif.icono} ${nombre}`;
            opt.dataset.label = device.label || '';

            if (device.deviceId === selectedCameraDeviceId) {
                opt.selected = true;
                encontradaPrevia = true;
                actualizarBadgeCamara(device.label);
            }
            cbo.appendChild(opt);
        });

        if (!encontradaPrevia && videoDevices.length > 0) {
            selectedCameraDeviceId = videoDevices[0].deviceId;
            cbo.value = selectedCameraDeviceId;
            actualizarBadgeCamara(videoDevices[0].label);
        }

        if (notificar && typeof Swal !== 'undefined') {
            const Toast = Swal.mixin({
                toast: true,
                position: 'top-end',
                showConfirmButton: false,
                timer: 2500,
                background: '#0d131f',
                color: '#ffffff'
            });
            Toast.fire({
                icon: 'info',
                title: `Detectadas ${videoDevices.length} cámara(s) conectadas`
            });
        }
    } catch (err) {
        console.error('Error enumerando dispositivos de video:', err);
    }
}

function cambiarDispositivoCamara(deviceId) {
    if (!deviceId) return;
    selectedCameraDeviceId = deviceId;
    localStorage.setItem('batallon_preferred_camera_id', deviceId);

    const cbo = document.getElementById('cboDispositivosCamara');
    if (cbo && cbo.selectedOptions.length > 0) {
        actualizarBadgeCamara(cbo.selectedOptions[0].dataset.label || cbo.selectedOptions[0].textContent);
    }

    if (stream && stream.active) {
        iniciarCamara();
    }
}

// ===== OBTENCIÓN DINÁMICA DE ELEMENTOS DEL DOM =====
// Evita referencias desactualizadas tras ciclos de UpdatePanel
function getCamElements() {
    return {
        video: document.getElementById('video'),
        canvas: document.getElementById('canvas'),
        imgCaptura: document.getElementById('imgCaptura'),
        estadoCamara: document.getElementById('estadoCamara'),
        cameraPlaceholder: document.getElementById('cameraPlaceholder'),
        cboCamaras: document.getElementById('cboDispositivosCamara'),
        hfImagen: document.getElementById('hfImagenBase64') || document.querySelector('[id$="hfImagenBase64"]'),
        hfImagenSegunda: document.getElementById('hfImagenBase64Segunda') || document.querySelector('[id$="hfImagenBase64Segunda"]'),
        hfPruebaVidaScore: document.getElementById('hfPruebaVidaScore') || document.querySelector('[id$="hfPruebaVidaScore"]'),
        btnValidar: document.getElementById('btnValidarFacial') || document.querySelector('[id$="btnValidarFacial"]'),
        pnlBiometrico: document.getElementById('pnlBiometrico')
    };
}

// ===== INICIAR SENSOR DE CÁMARA =====
function iniciarCamara() {
    const el = getCamElements();

    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
        console.error('❌ API de cámara no disponible en este navegador/contexto');
        if (el.estadoCamara) {
            el.estadoCamara.textContent = '❌ Navegador sin soporte WebRTC o contexto no seguro (HTTPS/localhost)';
            el.estadoCamara.style.color = '#ff6b6b';
        }
        if (typeof Swal !== 'undefined') {
            Swal.fire({
                icon: 'error',
                title: 'Sensor no compatible',
                text: 'El navegador no permite el acceso a la cámara o el sitio no se ejecuta bajo HTTPS / localhost.',
                background: '#0a0e17',
                color: '#ffffff',
                confirmButtonColor: '#00ffc8'
            });
        }
        return;
    }

    if (el.estadoCamara) {
        el.estadoCamara.textContent = '⏳ Activando sensor biométrico...';
        el.estadoCamara.style.color = '#ffd700';
    }

    // Detener stream previo si existiese
    if (stream && stream.active) {
        try {
            stream.getTracks().forEach(t => t.stop());
        } catch (e) { }
    }

    const videoConstraints = {
        width: { ideal: 640 },
        height: { ideal: 480 }
    };

    if (selectedCameraDeviceId) {
        videoConstraints.deviceId = { exact: selectedCameraDeviceId };
    } else {
        videoConstraints.facingMode = 'user';
    }

    navigator.mediaDevices.getUserMedia({
        video: videoConstraints,
        audio: false
    })
    .then(function (mediaStream) {
        stream = mediaStream;
        const currentEl = getCamElements();

        const videoTrack = mediaStream.getVideoTracks()[0];
        if (videoTrack) {
            const settings = videoTrack.getSettings ? videoTrack.getSettings() : null;
            if (settings && settings.deviceId) {
                selectedCameraDeviceId = settings.deviceId;
                localStorage.setItem('batallon_preferred_camera_id', selectedCameraDeviceId);
            }
        }

        // Una vez que el usuario otorga permisos, los nombres (labels) se desbloquean
        listarDispositivosCamara(false);

        if (currentEl.video) {
            currentEl.video.srcObject = mediaStream;
            currentEl.video.muted = true;
            currentEl.video.setAttribute('muted', '');
            currentEl.video.setAttribute('playsinline', '');
            currentEl.video.style.display = 'block';

            currentEl.video.onloadedmetadata = function () {
                currentEl.video.play().catch(function (err) {
                    console.log('Video play diferido:', err);
                });
            };
            currentEl.video.play().catch(function (err) {
                console.log('Video play inmediato:', err);
            });
        }

        if (currentEl.cameraPlaceholder) {
            currentEl.cameraPlaceholder.style.display = 'none';
        }

        if (currentEl.estadoCamara) {
            currentEl.estadoCamara.textContent = '✅ Sensor biométrico activo';
            currentEl.estadoCamara.style.color = '#00ffc8';
        }

        // Restaurar snapshot previo si existe
        restaurarSnapshotVisual();

        console.log('✅ Sensor biométrico conectado correctamente');
    })
    .catch(function (error) {
        console.error('❌ Error al acceder a la cámara:', error);
        const currentEl = getCamElements();
        if (currentEl.estadoCamara) {
            currentEl.estadoCamara.textContent = '❌ Error de sensor: ' + error.message;
            currentEl.estadoCamara.style.color = '#ff6b6b';
        }
        if (typeof Swal !== 'undefined') {
            Swal.fire({
                icon: 'error',
                title: 'Fallo de Conexión a la Cámara',
                text: 'No se pudo acceder al dispositivo de video. Verifique los permisos en el navegador.\n\nDetalle: ' + error.message,
                background: '#0a0e17',
                color: '#ffffff',
                confirmButtonColor: '#00ffc8'
            });
        }
    });
}

// ===== DETENER SENSOR DE CÁMARA =====
function detenerCamara() {
    if (stream) {
        stream.getTracks().forEach(track => track.stop());
        stream = null;
    }

    const el = getCamElements();
    if (el.video) {
        el.video.srcObject = null;
        el.video.style.display = 'none';
    }
    if (el.cameraPlaceholder) {
        el.cameraPlaceholder.style.display = 'block';
    }
    if (el.estadoCamara) {
        el.estadoCamara.textContent = '⏹️ Sensor biométrico en reposo';
        el.estadoCamara.style.color = 'rgba(255,255,255,0.4)';
    }
    console.log('⏹️ Sensor biométrico detenido');
}

// ===== CAPTURAR FOTOGRAMA =====
function capturarImagen() {
    const el = getCamElements();

    if (!stream || !stream.active) {
        console.warn('⚠️ Intento de captura sin cámara encendida');
        return false;
    }

    if (!el.video) {
        console.error('❌ Elemento video no encontrado en el DOM');
        return false;
    }

    try {
        let canvas = el.canvas;
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.id = 'canvas';
            canvas.style.display = 'none';
            document.body.appendChild(canvas);
        }

        const w = (el.video.videoWidth && el.video.videoWidth > 0) ? el.video.videoWidth : 640;
        const h = (el.video.videoHeight && el.video.videoHeight > 0) ? el.video.videoHeight : 480;

        canvas.width = w;
        canvas.height = h;

        const ctx = canvas.getContext('2d');
        ctx.drawImage(el.video, 0, 0, w, h);

        const dataUrl = canvas.toDataURL('image/jpeg', 0.92);

        if (!dataUrl || dataUrl.length < 100) {
            console.error('❌ Error: El fotograma capturado está vacío');
            return false;
        }

        // 1. Mostrar de inmediato la foto en la snapshot
        if (el.imgCaptura) {
            el.imgCaptura.src = dataUrl;
            el.imgCaptura.classList.add('has-image');
            el.imgCaptura.style.borderColor = '#00ffc8';
            el.imgCaptura.style.boxShadow = '0 0 14px rgba(0, 255, 200, 0.45)';
        }

        // 2. Guardar en memoria y sessionStorage para persistencia ante postbacks
        ultimaCapturaBase64 = dataUrl;
        try {
            sessionStorage.setItem('snapshotReciente', dataUrl);
        } catch (e) { }

        // 3. Pasar al campo oculto para el servidor ASP.NET
        if (el.hfImagen) {
            el.hfImagen.value = dataUrl;
        }

        if (el.estadoCamara) {
            el.estadoCamara.textContent = '✅ Fotograma capturado (' + w + 'x' + h + ')';
            el.estadoCamara.style.color = '#00ffc8';
        }

        console.log('📸 Fotograma capturado con éxito (' + w + 'x' + h + ')');
        return true;
    } catch (error) {
        console.error('❌ Error al capturar imagen:', error);
        if (el.estadoCamara) {
            el.estadoCamara.textContent = '❌ Error al capturar: ' + error.message;
            el.estadoCamara.style.color = '#ff6b6b';
        }
        return false;
    }
}

// ===== RESTAURAR MINIATURA SNAPSHOT =====
function restaurarSnapshotVisual() {
    const el = getCamElements();
    const snap = ultimaCapturaBase64 || sessionStorage.getItem('snapshotReciente');
    if (snap && el.imgCaptura) {
        el.imgCaptura.src = snap;
        el.imgCaptura.classList.add('has-image');
        el.imgCaptura.style.borderColor = '#00ffc8';
        el.imgCaptura.style.boxShadow = '0 0 10px rgba(0, 255, 200, 0.3)';
    }
    if (snap && el.hfImagen && !el.hfImagen.value) {
        el.hfImagen.value = snap;
    }
}

// ===== EFECTOS SONOROS TÁCTICOS SINTETIZADOS =====
function sonarTactico(tipo) {
    try {
        const AudioContext = window.AudioContext || window.webkitAudioContext;
        if (!AudioContext) return;
        const ctx = new AudioContext();
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.connect(gain);
        gain.connect(ctx.destination);

        if (tipo === 'scan') {
            osc.frequency.setValueAtTime(600, ctx.currentTime);
            osc.frequency.exponentialRampToValueAtTime(1400, ctx.currentTime + 0.18);
            gain.gain.setValueAtTime(0.08, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.18);
            osc.start();
            osc.stop(ctx.currentTime + 0.18);
        } else if (tipo === 'ok') {
            osc.frequency.setValueAtTime(523.25, ctx.currentTime);
            osc.frequency.setValueAtTime(659.25, ctx.currentTime + 0.08);
            osc.frequency.setValueAtTime(783.99, ctx.currentTime + 0.16);
            gain.gain.setValueAtTime(0.09, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.28);
            osc.start();
            osc.stop(ctx.currentTime + 0.28);
        } else if (tipo === 'denied') {
            osc.type = 'sawtooth';
            osc.frequency.setValueAtTime(300, ctx.currentTime);
            osc.frequency.setValueAtTime(200, ctx.currentTime + 0.12);
            gain.gain.setValueAtTime(0.12, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.26);
            osc.start();
            osc.stop(ctx.currentTime + 0.26);
        }
    } catch (e) {
        // Ignorar si el navegador bloquea audio sin interacción de usuario
    }
}

// ===== CAPTURAR UN FOTOGRAMA DEL VIDEO =====
function obtenerFotogramaDataUrl() {
    const el = getCamElements();
    if (!stream || !stream.active || !el.video) return null;

    try {
        let canvas = el.canvas;
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.id = 'canvas';
            canvas.style.display = 'none';
            document.body.appendChild(canvas);
        }

        let w = (el.video.videoWidth && el.video.videoWidth > 0) ? el.video.videoWidth : 640;
        let h = (el.video.videoHeight && el.video.videoHeight > 0) ? el.video.videoHeight : 480;

        // Limitar resolución a escala óptima (máx 800px) para acelerar detección Haar y ecualización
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
        ctx.drawImage(el.video, 0, 0, w, h);

        const dataUrl = canvas.toDataURL('image/jpeg', 0.90);
        return (dataUrl && dataUrl.length > 100) ? dataUrl : null;
    } catch (err) {
        console.error('Error al capturar frame:', err);
        return null;
    }
}

// ===== CAPTURAR Y DISPARAR VALIDACIÓN FACIAL CON PRUEBA DE VIDA (RÁFAGA 350ms) =====
function capturarYValidarFacial() {
    const el = getCamElements();

    if (!stream || !stream.active) {
        if (typeof Swal !== 'undefined') {
            Swal.fire({
                icon: 'warning',
                title: 'Sensor en Reposo',
                text: 'Presione primero el botón "Iniciar" para encender la cámara del sensor biométrico.',
                background: '#0a0e17',
                color: '#ffffff',
                confirmButtonColor: '#00ffc8'
            });
        }
        return;
    }

    // Sonido táctico de escaneo inicial
    sonarTactico('scan');

    // UI Militar: Modal de progreso táctico con Anti-Spoofing
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: '🛡️ Prueba de Vida Biométrica',
            html: '<div style="font-family: monospace; font-size: 0.92rem; text-align: left; padding: 12px; background: rgba(0,255,200,0.05); border: 1px solid rgba(0,255,200,0.25); border-radius: 6px;">' +
                  '<div id="hudPaso1" style="color: #00ffc8; margin-bottom: 8px;"><i class="bi bi-camera-fill me-1"></i> Fotograma 1/2: Capturado. Iniciando barrido temporal...</div>' +
                  '<div id="hudPaso2" style="color: #ffd700;"><i class="bi bi-hourglass-split me-1"></i> Fotograma 2/2: Muestreo de micro-movimientos biológicos (350ms)...</div>' +
                  '</div>',
            allowOutsideClick: false,
            showConfirmButton: false,
            background: '#0a0e17',
            color: '#ffffff',
            willOpen: () => {
                Swal.showLoading();
            }
        });
    }

    // 1. Fotograma 1 (t = 0ms)
    const frame1 = obtenerFotogramaDataUrl();
    if (!frame1) {
        if (typeof Swal !== 'undefined') {
            Swal.fire({
                icon: 'error',
                title: 'Error de Captura',
                text: 'No se pudo obtener el fotograma del sensor. Verifique que la imagen esté visible en el visor e intente nuevamente.',
                background: '#0a0e17',
                color: '#ffffff',
                confirmButtonColor: '#00ffc8'
            });
        }
        return;
    }

    // Mostrar de inmediato la foto en la snapshot
    if (el.imgCaptura) {
        el.imgCaptura.src = frame1;
        el.imgCaptura.classList.add('has-image');
        el.imgCaptura.style.borderColor = '#00ffc8';
        el.imgCaptura.style.boxShadow = '0 0 14px rgba(0, 255, 200, 0.45)';
    }

    ultimaCapturaBase64 = frame1;
    try {
        sessionStorage.setItem('snapshotReciente', frame1);
    } catch (e) { }

    if (el.hfImagen) {
        el.hfImagen.value = frame1;
    }

    // 2. Ráfaga biológica a los 350ms (intervalo fisiológico natural)
    setTimeout(function () {
        const frame2 = obtenerFotogramaDataUrl();
        const currentEl = getCamElements();

        if (frame2 && currentEl.hfImagenSegunda) {
            currentEl.hfImagenSegunda.value = frame2;
        }

        // Actualizar HUD
        const hud2 = document.getElementById('hudPaso2');
        if (hud2) {
            hud2.innerHTML = '<i class="bi bi-shield-check me-1"></i> Fotograma 2/2: Ráfaga completada. Cotejando LBPH militar...';
            hud2.style.color = '#00ffc8';
        }

        sonarTactico('scan');

        // 3. Disparar postback hacia btnValidarFacial
        const btnVal = currentEl.btnValidar;
        if (btnVal) {
            setTimeout(function () {
                btnVal.click();
            }, 80);
        } else {
            console.error('❌ Botón btnValidarFacial no encontrado en el DOM');
            if (typeof Swal !== 'undefined') {
                Swal.close();
            }
        }
    }, 350);
}

// ===== MANEJADOR TRAS COMPLETARSE UN ASYNC POSTBACK (UpdatePanel) =====
function onPostbackCompleto(sender, args) {
    console.log('🔄 UpdatePanel ciclo completado');

    // 1. Cerrar diálogo de carga de escaneo
    if (typeof Swal !== 'undefined' && Swal.isVisible()) {
        const title = Swal.getTitle();
        if (title && (title.textContent.includes('Escaneando') || title.textContent.includes('Prueba de Vida'))) {
            Swal.close();
        }
    }

    // 2. Re-asociar el stream activo a la nueva etiqueta <video> del DOM
    if (stream && stream.active) {
        const el = getCamElements();
        if (el.video) {
            el.video.srcObject = stream;
            el.video.muted = true;
            el.video.setAttribute('muted', '');
            el.video.setAttribute('playsinline', '');
            el.video.style.display = 'block';
            el.video.play().catch(function (e) {
                console.log('Replay stream postback:', e);
            });
        }
        if (el.cameraPlaceholder) {
            el.cameraPlaceholder.style.display = 'none';
        }
        if (el.estadoCamara) {
            el.estadoCamara.textContent = '✅ Sensor biométrico activo';
            el.estadoCamara.style.color = '#00ffc8';
        }
    }

    // 3. Restaurar la snapshot reciente en la miniatura
    restaurarSnapshotVisual();

    // 4. Refrescar lista de cámaras en caso de re-renderizado
    listarDispositivosCamara(false);
}

// ===== ACTUALIZAR RELOJ EN TIEMPO REAL =====
function actualizarFechaHora() {
    const ahora = new Date();
    const opciones = {
        weekday: 'short',
        day: '2-digit',
        month: 'short',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit'
    };
    const fechaHora = ahora.toLocaleDateString('es-CO', opciones);
    const lblFecha = document.querySelector('.header-badge');
    if (lblFecha && !lblFecha.textContent.includes('ID:')) {
        lblFecha.innerHTML = `<i class="bi bi-clock me-1"></i> ${fechaHora}`;
    }
}

// ===== REGISTRAR EVENTOS GLOBALES =====
function inicializarEventosGlobales() {
    // Restaurar miniatura previa si existe en sessionStorage
    restaurarSnapshotVisual();

    // Detectar dispositivos de cámara conectados (Integrada / USB)
    listarDispositivosCamara(false);

    // Escuchar cuando se conecta o desconecta una cámara USB en caliente
    if (navigator.mediaDevices && navigator.mediaDevices.addEventListener) {
        navigator.mediaDevices.addEventListener('devicechange', function () {
            console.log('🔄 Dispositivo de hardware modificado (USB conectado/desconectado)');
            listarDispositivosCamara(true);
        });
    }

    // Reloj
    actualizarFechaHora();
    setInterval(actualizarFechaHora, 1000);

    // Enter en input de documento
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            const input = document.getElementById('txtDocumento');
            if (input && document.activeElement === input) {
                const btn = document.getElementById('btnBuscarDocumento');
                if (btn) {
                    e.preventDefault();
                    btn.click();
                }
            }
        }
    });

    // Registrar en PageRequestManager si ya está listo
    if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        const prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm && !prm._controlAccesoRegistrado) {
            prm._controlAccesoRegistrado = true;
            prm.add_endRequest(function (sender, args) {
                onPostbackCompleto(sender, args);
            });
            console.log('✅ PageRequestManager listener registrado');
        }
    }
}

// Inicialización en DOMContentLoaded
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', inicializarEventosGlobales);
} else {
    inicializarEventosGlobales();
}

// Inicialización adicional en window load
window.addEventListener('load', function () {
    restaurarSnapshotVisual();

    if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        const prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm && !prm._controlAccesoRegistrado) {
            prm._controlAccesoRegistrado = true;
            prm.add_endRequest(function (sender, args) {
                onPostbackCompleto(sender, args);
            });
            console.log('✅ PageRequestManager listener registrado en window.load');
        }
    }
});

console.log('🎯 Módulo ControlAcceso.js cargado correctamente.');