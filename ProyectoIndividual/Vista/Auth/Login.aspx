<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoIndividual.Vista.Auth.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Sistema de Seguridad - Batallón de Drones</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />

    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />

    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    <link href="../Statics/CSS/Login.css" rel="stylesheet" />
     <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>    

</head>

<body>    
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
        <div class="hero-container">

            <!-- ===== SECCIÓN HERO ===== -->
            <div class="hero-section">

                <!-- Partículas -->
                <div class="particle"></div>
                <div class="particle"></div>
                <div class="particle"></div>
                <div class="particle"></div>
                <div class="particle"></div>

                <!-- Imagen Heroe -->
                <div class="hero-image">
                    <img src="../Imagenes/images.png" alt="Batallón de Drones" />
                    <!-- Reemplaza la URL de arriba con tu imagen real -->
                </div>

                <!-- Texto Heroe -->
                <h1 class="hero-title">SISTEMA DE<br>
                    <span>SEGURIDAD</span>
                </h1>
                <p class="hero-subtitle">Batallón de Drones</p>

                <div class="hero-badge">
                    <i class="fa-solid fa-drone me-2"></i>Tecnología de Punta
                </div>
            </div>

            <!-- ===== SECCIÓN LOGIN ===== -->
            <div class="login-section">

                <!-- Logo -->
                <div class="logo-area">
                    <img src="../Imagenes/escudo-ejercito.png" alt="Ejército Nacional">
                </div>

                <h2 class="title">ACCESO <span>SEGURO</span></h2>
                <p class="subtitle">Plataforma de Control y Vigilancia</p>

                <!-- Correo -->
                <div class="mb-3">
                    <label class="form-label">
                        <i class="fa-regular fa-envelope me-2"></i>Correo Institucional
                    </label>
                    <div class="input-group">
                        <span class="input-group-text">
                            <i class="fa-regular fa-envelope"></i>
                        </span>
                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            placeholder="usuario@ejercito.mil.co">
                        </asp:TextBox>
                    </div>
                </div>

                <!-- Contraseña -->
                <div class="mb-4">
                    <label class="form-label">
                        <i class="fa-regular fa-lock me-2"></i>Contraseña
                    </label>
                    <div class="input-group">
                        <span class="input-group-text">
                            <i class="fa-regular fa-lock"></i>
                        </span>
                        <asp:TextBox
                            ID="txtClave"
                            runat="server"
                            TextMode="Password"
                            CssClass="form-control"
                            placeholder="••••••••">
                        </asp:TextBox>
                        <button class="btn btn-eye" type="button" onclick="togglePassword()">
                            <i id="iconoPassword" class="fa-regular fa-eye"></i>
                        </button>
                    </div>
                </div>

                <!-- Botón -->
                <div class="d-grid">
                    <asp:Button
                        ID="btnIngresar"
                        runat="server"
                        Text="INGRESAR AL SISTEMA"
                        CssClass="btn btn-login"
                        OnClick="btnIngresar_Click" />
                </div>

                <!-- Mensaje -->
                <div class="text-center mt-3">
                    <asp:Label
                        ID="lblMensaje"
                        runat="server"
                        CssClass="error-label">
                    </asp:Label>
                </div>

                <!-- Footer -->
                <div class="footer-text">
                    <i class="fa-solid fa-shield"></i>
                    Acceso Seguro • Ejército Nacional de Colombia
                </div>

            </div>

        </div>

    </form>
   
    <script>
        function togglePassword() {
            var txt = document.getElementById("<%= txtClave.ClientID %>");
            var icon = document.getElementById("iconoPassword");

            if (txt.type === "password") {
                txt.type = "text";
                icon.classList.remove("fa-eye");
                icon.classList.add("fa-eye-slash");
            } else {
                txt.type = "password";
                icon.classList.remove("fa-eye-slash");
                icon.classList.add("fa-eye");
            }
        }
    </script>

</body>
</html>
