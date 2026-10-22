<%@ Page Title="Editar Usuario" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="EditarUsuario.aspx.cs" Inherits="ProyectoIndividual.Vista.Administracion.EditarUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    
    <style>
        .form-user-container {
            width: 100%;
            max-width: 950px;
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
            color: #38bdf8;
            background: rgba(56, 189, 248, 0.12);
            padding: 12px;
            border-radius: 14px;
            border: 1px solid rgba(56, 189, 248, 0.3);
            box-shadow: 0 0 15px rgba(56, 189, 248, 0.2);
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

        .user-status-card {
            background: rgba(30, 41, 59, 0.6);
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: 14px;
            padding: 20px;
            margin-bottom: 25px;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
        }

        .user-avatar-badge {
            width: 55px;
            height: 55px;
            border-radius: 50%;
            background: linear-gradient(135deg, #0284c7 0%, #00ffc8 100%);
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.6rem;
            font-weight: 700;
            color: #0a0e17;
            box-shadow: 0 0 15px rgba(0, 255, 200, 0.3);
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

        .badge-military {
            padding: 6px 14px;
            border-radius: 20px;
            font-size: 0.82rem;
            font-weight: 600;
            display: inline-flex;
            align-items: center;
            gap: 6px;
        }

        .badge-active {
            background: rgba(16, 185, 129, 0.2);
            color: #10b981;
            border: 1px solid rgba(16, 185, 129, 0.4);
        }

        .badge-inactive {
            background: rgba(239, 68, 68, 0.2);
            color: #ef4444;
            border: 1px solid rgba(239, 68, 68, 0.4);
        }

        .badge-role-admin {
            background: rgba(245, 158, 11, 0.2);
            color: #f59e0b;
            border: 1px solid rgba(245, 158, 11, 0.4);
        }

        .badge-role-guard {
            background: rgba(59, 130, 246, 0.2);
            color: #60a5fa;
            border: 1px solid rgba(59, 130, 246, 0.4);
        }

        .password-toggle-box {
            background: rgba(30, 41, 59, 0.35);
            border: 1px dashed rgba(255, 255, 255, 0.2);
            border-radius: 12px;
            padding: 20px;
            margin-top: 15px;
            margin-bottom: 25px;
        }

        .btn-military {
            padding: 12px 24px;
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

        .btn-military-success {
            background: linear-gradient(135deg, #10b981 0%, #059669 100%);
            color: #ffffff !important;
            box-shadow: 0 4px 15px rgba(16, 185, 129, 0.3);
        }

        .btn-military-success:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 22px rgba(16, 185, 129, 0.45);
        }

        .btn-military-danger {
            background: linear-gradient(135deg, #ef4444 0%, #dc2626 100%);
            color: #ffffff !important;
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

            .user-status-card {
                flex-direction: column;
                align-items: flex-start;
                gap: 14px;
            }

            .user-form-actions {
                flex-direction: column;
                align-items: stretch !important;
                gap: 12px;
            }

            .user-form-actions .btn-military {
                width: 100%;
                justify-content: center;
            }

            .user-form-actions .btn-group-actions {
                display: flex;
                flex-direction: column;
                width: 100%;
                gap: 10px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="form-user-container">
        <div class="glass-panel">
            
            <asp:HiddenField ID="hfIdUsuario" runat="server" />

            <!-- ENCABEZADO MILITAR -->
            <div class="panel-header">
                <div class="panel-title">
                    <i class="bi bi-person-gear"></i>
                    <div>
                        <h2>Modificar Cuenta de Usuario</h2>
                        <p>Actualización de perfil, privilegios de acceso y estado operativo</p>
                    </div>
                </div>

                <div>
                    <a href="GestionUsuarios.aspx" class="btn-military btn-military-secondary">
                        <i class="bi bi-arrow-left"></i> Volver al Directorio
                    </a>
                </div>
            </div>

            <!-- CUERPO DEL FORMULARIO -->
            <div class="form-section">

                <!-- TARJETA DE ESTADO ACTUAL -->
                <div class="user-status-card">
                    <div class="d-flex align-items-center gap-3">
                        <div class="user-avatar-badge">
                            <asp:Literal ID="litAvatarInicial" runat="server">U</asp:Literal>
                        </div>
                        <div>
                            <h4 class="text-light fw-bold m-0">
                                <asp:Literal ID="litNombreHeader" runat="server" />
                            </h4>
                            <p class="text-muted m-0 small">
                                ID Usuario: #<asp:Literal ID="litIdDisplay" runat="server" /> &bull; 
                                Correo: <asp:Literal ID="litEmailDisplay" runat="server" />
                            </p>
                        </div>
                    </div>

                    <div class="d-flex align-items-center gap-2">
                        <span id="badgeEstadoSpan" runat="server" class="badge-military badge-active">
                            <i id="iconEstadoI" runat="server" class="bi bi-check-circle-fill"></i>
                            <asp:Literal ID="litEstadoTexto" runat="server">Activo</asp:Literal>
                        </span>

                        <span id="badgeRolSpan" runat="server" class="badge-military badge-role-admin">
                            <i class="bi bi-shield-lock"></i>
                            <asp:Literal ID="litRolTexto" runat="server">Administrador</asp:Literal>
                        </span>
                    </div>
                </div>

                <!-- SECCIÓN 1: DATOS BÁSICOS Y ROL -->
                <div class="section-title-bar">
                    <i class="bi bi-person-lines-fill"></i> Parámetros de Perfil y Rol
                </div>

                <div class="row g-3 mb-4">
                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-person-fill"></i> Nombre Completo <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control form-control-military" MaxLength="150" />
                        <small class="text-muted">Nombre y apellidos o grado del oficial / guardia.</small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-envelope-fill"></i> Correo Electrónico Institucional <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control form-control-military" MaxLength="150" />
                        <small class="text-muted">Cuenta única requerida para el ingreso a la plataforma.</small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label-military">
                            <i class="bi bi-shield-check"></i> Rol Militar Asignado <span class="text-danger">*</span>
                        </label>
                        <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Seleccione Rol --" Value="0" />
                        </asp:DropDownList>
                        <small class="text-muted">Define los módulos y permisos operativos concedidos.</small>
                    </div>

                    <div class="col-md-6 d-flex align-items-center">
                        <div class="form-check form-switch p-3 mt-3 w-100" style="background: rgba(10, 14, 23, 0.5); border-radius: 10px; border: 1px solid rgba(255,255,255,0.08);">
                            <asp:CheckBox ID="chkActivo" runat="server" CssClass="form-check-input" ClientIDMode="Static" />
                            <label class="form-check-label text-light fw-bold ms-2" for="chkActivo">
                                Estado Operativo: Cuenta Habilitada / Activa
                            </label>
                            <small class="text-muted d-block ms-2">
                                Al desmarcar esta opción, el usuario no podrá iniciar sesión y se revocarán accesos de inmediato.
                            </small>
                        </div>
                    </div>
                </div>

                <!-- SECCIÓN 2: RESTABLECIMIENTO OPCIONAL DE CONTRASEÑA -->
                <div class="section-title-bar">
                    <i class="bi bi-key-fill"></i> Actualización de Contraseña (Opcional)
                </div>

                <div class="password-toggle-box">
                    <p class="text-muted small mb-3">
                        <i class="bi bi-info-circle text-info"></i> <strong>Nota:</strong> Deje los siguientes campos en blanco si desea <strong>mantener intacta</strong> la contraseña actual del usuario. Si especifica una nueva contraseña, será recalculada y cifrada con algoritmo <strong>PBKDF2</strong>.
                    </p>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label-military">
                                <i class="bi bi-lock"></i> Nueva Contraseña (Opcional)
                            </label>
                            <asp:TextBox ID="txtNuevaClave" runat="server" TextMode="Password" CssClass="form-control form-control-military" 
                                placeholder="Dejar en blanco para no cambiarla" />
                            <small class="text-muted">Mínimo 6 caracteres si se desea modificar.</small>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label-military">
                                <i class="bi bi-lock-fill"></i> Confirmar Nueva Contraseña
                            </label>
                            <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" CssClass="form-control form-control-military" 
                                placeholder="Repita la nueva contraseña" />
                            <small class="text-muted">Debe coincidir con el campo de nueva contraseña.</small>
                        </div>
                    </div>
                </div>

                <!-- BOTONES DE ACCIÓN -->
                <div class="user-form-actions d-flex justify-content-between align-items-center pt-3 border-top border-secondary border-opacity-25 flex-wrap gap-2">
                    <div>
                        <!-- Botón de reactivación directa si está desactivado -->
                        <asp:Button ID="btnReactivarDirecto" runat="server" CssClass="btn-military btn-military-success" 
                            Text="⚡ Reactivar Cuenta Inmediatamente" OnClick="btnReactivarDirecto_Click" Visible="false" />
                    </div>

                    <div class="btn-group-actions d-flex gap-2">
                        <a runat="server" href="~/Vista/Administracion/GestionUsuarios.aspx" class="btn-military btn-military-secondary">
                            <i class="bi bi-x-circle"></i> Cancelar
                        </a>
                        <asp:Button ID="btnGuardarCambios" runat="server" CssClass="btn-military btn-military-primary" 
                            Text="Guardar Cambios" OnClick="btnGuardarCambios_Click" />
                    </div>
                </div>

            </div>

        </div>
    </div>
</asp:Content>
