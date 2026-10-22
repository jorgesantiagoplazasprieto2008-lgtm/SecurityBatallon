<%@ Page Title="Registrar Usuario" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="RegistrarUsuario.aspx.cs" Inherits="ProyectoIndividual.Vista.Administracion.RegistrarUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    
    <style>
        .form-user-container {
            width: 100%;
            max-width: 900px;
            margin: 0 auto;
            padding: 10px 0;
            animation: fadeIn 0.4s ease;
        }

        .glass-panel {
            background: rgba(15, 23, 42, 0.85);
            border: 1px solid rgba(0, 255, 200, 0.2);
            border-radius: 20px;
            backdrop-filter: blur(20px);
            box-shadow: 0 20px 45px rgba(0, 0, 0, 0.6);
            overflow: hidden;
        }

        .panel-header {
            padding: 24px 30px;
            background: linear-gradient(135deg, rgba(30, 41, 59, 0.85) 0%, rgba(15, 23, 42, 0.95) 100%);
            border-bottom: 1px solid rgba(255, 255, 255, 0.1);
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .panel-title {
            display: flex;
            align-items: center;
            gap: 16px;
        }

        .panel-title i {
            font-size: 2.2rem;
            color: #00ffc8;
            background: rgba(0, 255, 200, 0.12);
            padding: 12px;
            border-radius: 14px;
            border: 1px solid rgba(0, 255, 200, 0.3);
            box-shadow: 0 0 15px rgba(0, 255, 200, 0.2);
        }

        .panel-title h2 {
            font-size: 1.6rem;
            font-weight: 700;
            color: #ffffff;
            margin: 0;
            letter-spacing: 0.5px;
        }

        .panel-title p {
            margin: 0;
            font-size: 0.88rem;
            color: rgba(255, 255, 255, 0.65);
        }

        .form-section {
            padding: 30px;
        }

        .section-title-bar {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 1px solid rgba(255, 255, 255, 0.08);
            color: #00ffc8;
            font-size: 1.05rem;
            font-weight: 600;
        }

        .form-label-military {
            font-size: 0.88rem;
            font-weight: 600;
            color: rgba(255, 255, 255, 0.85);
            margin-bottom: 8px;
            display: flex;
            align-items: center;
            gap: 6px;
        }

        .form-label-military i {
            color: #00ffc8;
        }

        .form-control-military, .form-select-military {
            background: rgba(10, 14, 23, 0.8) !important;
            border: 1px solid rgba(255, 255, 255, 0.15) !important;
            color: #ffffff !important;
            border-radius: 10px !important;
            padding: 12px 16px !important;
            font-size: 0.95rem !important;
            transition: all 0.3s ease !important;
        }

        .form-control-military:focus, .form-select-military:focus {
            border-color: #00ffc8 !important;
            box-shadow: 0 0 15px rgba(0, 255, 200, 0.25) !important;
            background: rgba(15, 23, 42, 0.95) !important;
        }

        .security-notice-card {
            background: rgba(30, 41, 59, 0.5);
            border: 1px solid rgba(0, 255, 200, 0.15);
            border-radius: 12px;
            padding: 16px 20px;
            margin-top: 15px;
            margin-bottom: 25px;
        }

        .btn-military {
            padding: 12px 26px;
            font-weight: 600;
            border-radius: 10px;
            font-size: 0.95rem;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            transition: all 0.3s ease;
            text-decoration: none;
            border: none;
        }

        .btn-military-primary {
            background: linear-gradient(135deg, #00ffc8 0%, #00b4d8 100%);
            color: #0a0e17 !important;
            box-shadow: 0 4px 15px rgba(0, 255, 200, 0.3);
        }

        .btn-military-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 22px rgba(0, 255, 200, 0.45);
        }

        .btn-military-secondary {
            background: rgba(30, 41, 59, 0.8);
            color: #e2e8f0 !important;
            border: 1px solid rgba(255, 255, 255, 0.15);
        }

        .btn-military-secondary:hover {
            background: rgba(51, 65, 85, 0.9);
            color: #ffffff !important;
            border-color: rgba(255, 255, 255, 0.3);
        }

        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(10px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @media (max-width: 768px) {
            .form-user-container {
                padding: 0;
            }

            .panel-header {
                flex-direction: column;
                align-items: stretch;
                padding: 18px 20px;
                gap: 14px;
            }

            .panel-header .btn-military {
                width: 100%;
                justify-content: center;
            }

            .form-section {
                padding: 20px 16px;
            }

            .user-form-actions {
                flex-direction: column;
                width: 100%;
                gap: 10px !important;
            }

            .user-form-actions .btn-military {
                width: 100%;
                justify-content: center;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-user-container">
        <div class="glass-panel">
            
            <!-- ENCABEZADO MILITAR -->
            <div class="panel-header">
                <div class="panel-title">
                    <i class="bi bi-person-plus-fill"></i>
                    <div>
                        <h2>Registrar Nuevo Usuario Militar</h2>
                        <p>Creación de cuenta de sistema con protección criptográfica PBKDF2</p>
                    </div>
                </div>

                <div>
                    <a runat="server" href="~/Vista/Administracion/GestionUsuarios.aspx" class="btn-military btn-military-secondary">
                        <i class="bi bi-arrow-left"></i> Volver al Directorio
                    </a>
                </div>
            </div>

            <!-- FORMULARIO DE REGISTRO -->
            <div class="form-section">
                
                <div class="section-title-bar">
                    <i class="bi bi-person-badge"></i> Información de Identidad y Rol
                </div>

                <div class="row g-3 mb-4">
                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-person-lines-fill"></i> Nombre Completo <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control form-control-military" 
                            placeholder="Ej: Mayor Carlos Rodríguez" MaxLength="150" />
                        <small class="text-muted">Nombre y apellidos del funcionario del batallón.</small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-envelope-at"></i> Correo Electrónico Institucional <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control form-control-military" 
                            placeholder="ejemplo@batallon.mil.co" MaxLength="150" />
                        <small class="text-muted">Utilizado para inicio de sesión único en el sistema.</small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-shield-check"></i> Rol Militar en el Sistema <span class="text-danger">*</span>
                        </label>
                        <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Seleccione Rol --" Value="0" />
                        </asp:DropDownList>
                        <small class="text-muted">Determina los privilegios y accesos a los módulos.</small>
                    </div>

                    <div class="col-md-6 d-flex align-items-center">
                        <div class="form-check form-switch p-3 mt-3 w-100" style="background: rgba(10, 14, 23, 0.5); border-radius: 10px; border: 1px solid rgba(255,255,255,0.08);">
                            <asp:CheckBox ID="chkActivo" runat="server" CssClass="form-check-input" Checked="true" ClientIDMode="Static" />
                            <label class="form-check-label text-light fw-bold ms-2" for="chkActivo">
                                Cuenta Habilitada / Activa inmediatamente
                            </label>
                            <small class="text-muted d-block ms-2">Si se desmarca, la cuenta quedará en espera y no podrá acceder.</small>
                        </div>
                    </div>
                </div>

                <div class="section-title-bar">
                    <i class="bi bi-key-fill"></i> Credenciales de Acceso
                </div>

                <div class="row g-3 mb-2">
                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-lock-fill"></i> Contraseña Inicial <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" CssClass="form-control form-control-military" 
                            placeholder="Mínimo 6 caracteres" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-lock"></i> Confirmar Contraseña <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" CssClass="form-control form-control-military" 
                            placeholder="Repita la contraseña" />
                    </div>
                </div>

                <!-- AVISO DE SEGURIDAD Y AUDITORÍA -->
                <div class="security-notice-card">
                    <div class="d-flex align-items-start gap-3">
                        <i class="bi bi-shield-lock-fill text-info fs-3"></i>
                        <div>
                            <strong class="text-info">Seguridad Militar de Credenciales:</strong>
                            <p class="m-0 small text-light" style="opacity: 0.85;">
                                La contraseña será protegida de forma unidireccional utilizando <strong>PBKDF2 con salting criptográfico aleatorio</strong> (10.000 iteraciones SHA-1/HMAC). La creación de este usuario quedará auditada con su identificador de administrador e IP del equipo.
                            </p>
                        </div>
                    </div>
                </div>

                <!-- BOTONES DE ACCIÓN -->
                <div class="user-form-actions d-flex justify-content-end gap-3 pt-3 border-top border-secondary border-opacity-25">
                    <a runat="server" href="~/Vista/Administracion/GestionUsuarios.aspx" class="btn-military btn-military-secondary">
                        <i class="bi bi-x-circle"></i> Cancelar
                    </a>
                    <asp:Button ID="btnGuardar" runat="server" CssClass="btn-military btn-military-primary" 
                        Text="Guardar Usuario" OnClick="btnGuardar_Click" />
                </div>

            </div>

        </div>
    </div>
</asp:Content>
