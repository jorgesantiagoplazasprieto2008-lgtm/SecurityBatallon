<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="ProyectoIndividual.Vista.Statics.Error" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Error del Sistema - Batallón de Seguridad</title>

    <!-- Bootstrap 5 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">

    <style>
        body {
            font-family: 'Poppins', sans-serif;
            background: linear-gradient(135deg, #0f0c20 0%, #151d2a 100%);
            color: #ffffff;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0;
            padding: 20px;
        }

        .error-card {
            background: rgba(255, 255, 255, 0.04);
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: 24px;
            backdrop-filter: blur(20px);
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.6);
            max-width: 550px;
            width: 100%;
            padding: 40px 30px;
            text-center: center;
            animation: fadeIn 0.5s ease-in-out;
        }

        .error-icon {
            font-size: 4rem;
            color: #ff4757;
            margin-bottom: 20px;
            text-shadow: 0 0 20px rgba(255, 71, 87, 0.4);
        }

        .error-title {
            font-size: 1.6rem;
            font-weight: 700;
            color: #ffffff;
            margin-bottom: 10px;
            letter-spacing: 1px;
        }

        .error-message {
            color: rgba(255, 255, 255, 0.7);
            font-size: 0.95rem;
            line-height: 1.6;
            margin-bottom: 25px;
            background: rgba(255, 71, 87, 0.08);
            border: 1px solid rgba(255, 71, 87, 0.2);
            padding: 15px;
            border-radius: 12px;
        }

        .timer-box {
            background: rgba(0, 255, 200, 0.05);
            border: 1px solid rgba(0, 255, 200, 0.2);
            border-radius: 14px;
            padding: 15px;
            margin-bottom: 25px;
        }

        .timer-text {
            color: #00ffc8;
            font-size: 1.1rem;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .timer-seconds {
            font-size: 2rem;
            font-weight: 800;
            color: #ffd700;
        }

        .progress-bar-container {
            width: 100%;
            height: 6px;
            background: rgba(255, 255, 255, 0.1);
            border-radius: 3px;
            overflow: hidden;
            margin-top: 10px;
        }

        .progress-bar-fill {
            height: 100%;
            background: linear-gradient(90deg, #00ffc8, #ffd700);
            width: 100%;
            transition: width 1s linear;
        }

        .btn-action {
            background: linear-gradient(135deg, #00ffc8 0%, #00b894 100%);
            color: #0f0c20;
            font-weight: 700;
            border: none;
            padding: 12px 25px;
            border-radius: 12px;
            text-decoration: none;
            display: inline-block;
            transition: all 0.3s ease;
            box-shadow: 0 4px 15px rgba(0, 255, 200, 0.3);
        }

        .btn-action:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(0, 255, 200, 0.5);
            color: #0f0c20;
        }

        .btn-secondary-action {
            background: transparent;
            color: rgba(255, 255, 255, 0.8);
            border: 1px solid rgba(255, 255, 255, 0.2);
            font-weight: 500;
            padding: 12px 25px;
            border-radius: 12px;
            text-decoration: none;
            display: inline-block;
            margin-left: 10px;
            transition: all 0.3s ease;
        }

        .btn-secondary-action:hover {
            background: rgba(255, 255, 255, 0.1);
            color: #ffffff;
        }

        @keyframes fadeIn {
            from { opacity: 0; transform: scale(0.95); }
            to { opacity: 1; transform: scale(1); }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="error-card text-center">
            <div class="error-icon">
                <i class="fa-solid fa-triangle-exclamation"></i>
            </div>

            <h2 class="error-title">
                <asp:Label ID="lblTituloError" runat="server" Text="Error de Sistema o Sesión" />
            </h2>

            <div class="error-message">
                <asp:Label ID="lblMensajeError" runat="server" Text="Se ha producido un error o su sesión ha caducado. Será redirigido automáticamente." />
            </div>

            <!-- CONTADOR DE AUTO-REDIRECCIÓN -->
            <div class="timer-box">
                <div class="timer-text">
                    <i class="fa-solid fa-clock-rotate-left me-2"></i>Redirigiendo automáticamente en:
                </div>
                <div class="timer-seconds" id="lblSegundos">5</div>
                <div class="progress-bar-container">
                    <div class="progress-bar-fill" id="progressBar"></div>
                </div>
            </div>

            <!-- BOTONES DE ACCIÓN MANUAL -->
            <div>
                <a id="btnRedirigirYa" runat="server" href="~/Vista/Auth/Login.aspx" class="btn-action">
                    <i class="fa-solid fa-right-to-bracket me-2"></i>Ir Ahora
                </a>
                <a runat="server" href="~/Vista/Monitoreo/ControlAcceso.aspx" class="btn-secondary-action">
                    <i class="fa-solid fa-house me-2"></i>Inicio
                </a>
            </div>
        </div>
    </form>

    <script>
        // Lógica JavaScript de autoredirección
        let segundos = parseInt('<%= SegundosRedireccion %>', 10) || 5;
        const totalSegundos = segundos;
        const targetUrl = "<%= HttpUtility.JavaScriptStringEncode(UrlRedireccion) %>";

        const lblSegundos = document.getElementById("lblSegundos");
        const progressBar = document.getElementById("progressBar");

        if (lblSegundos) {
            lblSegundos.innerText = segundos;
        }

        const interval = setInterval(function () {
            segundos--;
            if (lblSegundos) {
                lblSegundos.innerText = segundos;
            }

            if (progressBar) {
                const porcentaje = (segundos / totalSegundos) * 100;
                progressBar.style.width = porcentaje + "%";
            }

            if (segundos <= 0) {
                clearInterval(interval);
                window.location.href = targetUrl;
            }
        }, 1000);
    </script>
</body>
</html>
