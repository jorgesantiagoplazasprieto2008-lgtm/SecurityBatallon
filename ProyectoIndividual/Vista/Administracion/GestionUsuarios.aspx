 <%@ Page Title="Gestión de Usuarios y Actividad" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="GestionUsuarios.aspx.cs" Inherits="ProyectoIndividual.Vista.Administracion.GestionUsuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    
    <style>
        .admin-users-container {
            width: 100%;
            max-width: 100%;
            padding: 0;
            box-sizing: border-box;
            animation: fadeIn 0.4s ease;
        }

        /* ===== TARJETA PRINCIPAL ===== */
        .glass-panel {
            background: rgba(15, 23, 42, 0.75);
            border: 1px solid rgba(0, 255, 200, 0.15);
            border-radius: 20px;
            backdrop-filter: blur(15px);
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.5);
            overflow: hidden;
            margin-bottom: 25px;
            width: 100%;
            max-width: 100%;
            box-sizing: border-box;
        }

        .panel-header {
            padding: 22px 28px;
            background: linear-gradient(135deg, rgba(30, 41, 59, 0.7) 0%, rgba(15, 23, 42, 0.9) 100%);
            border-bottom: 1px solid rgba(255, 255, 255, 0.08);
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .panel-title {
            display: flex;
            align-items: center;
            gap: 14px;
        }

        .panel-title i {
            font-size: 2rem;
            color: #00ffc8;
            background: rgba(0, 255, 200, 0.1);
            padding: 10px;
            border-radius: 12px;
            border: 1px solid rgba(0, 255, 200, 0.25);
        }

        .panel-title h2 {
            font-size: 1.5rem;
            font-weight: 700;
            color: #ffffff;
            margin: 0;
            letter-spacing: 0.5px;
        }

        .panel-title p {
            margin: 0;
            font-size: 0.85rem;
            color: rgba(255, 255, 255, 0.6);
        }

        /* ===== NAV TABS PERSONALIZADOS ===== */
        .military-tabs {
            display: flex;
            gap: 10px;
            padding: 0 20px;
            background: rgba(10, 14, 23, 0.95);
            border-bottom: 1px solid rgba(255, 255, 255, 0.08);
            overflow-x: auto;
            white-space: nowrap;
        }

        .military-tab-btn {
            background: transparent;
            border: none;
            color: rgba(255, 255, 255, 0.6);
            padding: 14px 22px;
            font-weight: 600;
            font-size: 0.95rem;
            display: flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            border-bottom: 3px solid transparent;
            transition: all 0.25s ease;
        }

        .military-tab-btn:hover {
            color: #ffffff;
            background: rgba(255, 255, 255, 0.03);
        }

        .military-tab-btn.active {
            color: #00ffc8;
            border-bottom-color: #00ffc8;
            background: rgba(0, 255, 200, 0.05);
        }

        .tab-content-section {
            padding: 24px 28px;
        }

        /* ===== TARJETAS KPI ===== */
        .kpi-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 18px;
            margin-bottom: 24px;
        }

        .kpi-card {
            background: linear-gradient(135deg, rgba(30, 41, 59, 0.6) 0%, rgba(15, 23, 42, 0.8) 100%);
            border: 1px solid rgba(255, 255, 255, 0.08);
            border-radius: 16px;
            padding: 18px 20px;
            display: flex;
            align-items: center;
            gap: 16px;
            transition: transform 0.2s ease, border-color 0.2s ease;
        }

        .kpi-card:hover {
            transform: translateY(-3px);
            border-color: rgba(0, 255, 200, 0.3);
        }

        .kpi-icon {
            width: 48px;
            height: 48px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.5rem;
        }

        .kpi-icon.cyan { background: rgba(0, 255, 200, 0.12); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.3); }
        .kpi-icon.green { background: rgba(16, 185, 129, 0.12); color: #10b981; border: 1px solid rgba(16, 185, 129, 0.3); }
        .kpi-icon.gold { background: rgba(212, 175, 55, 0.12); color: #d4af37; border: 1px solid rgba(212, 175, 55, 0.3); }
        .kpi-icon.blue { background: rgba(59, 130, 246, 0.12); color: #3b82f6; border: 1px solid rgba(59, 130, 246, 0.3); }

        .kpi-data h3 {
            margin: 0;
            font-size: 1.6rem;
            font-weight: 700;
            color: #ffffff;
        }

        .kpi-data p {
            margin: 0;
            font-size: 0.8rem;
            color: rgba(255, 255, 255, 0.6);
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        /* ===== TOOLBAR Y FILTROS ===== */
        .filter-toolbar {
            background: rgba(10, 14, 23, 0.6);
            border: 1px solid rgba(255, 255, 255, 0.08);
            border-radius: 14px;
            padding: 16px 20px;
            margin-bottom: 22px;
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 12px;
            width: 100%;
            max-width: 100%;
            box-sizing: border-box;
        }

        .form-control-military, .form-select-military {
            background: rgba(15, 23, 42, 0.9);
            border: 1px solid rgba(255, 255, 255, 0.15);
            color: #ffffff;
            border-radius: 10px;
            padding: 8px 14px;
            font-size: 0.9rem;
            transition: all 0.2s ease;
        }

        .form-control-military:focus, .form-select-military:focus {
            background: rgba(15, 23, 42, 1);
            border-color: #00ffc8;
            box-shadow: 0 0 10px rgba(0, 255, 200, 0.2);
            color: #ffffff;
            outline: none;
        }

        .btn-military {
            border-radius: 10px;
            padding: 9px 18px;
            font-weight: 600;
            font-size: 0.9rem;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            transition: all 0.25s ease;
            cursor: pointer;
            border: none;
            text-decoration: none;
        }

        .btn-military-primary {
            background: linear-gradient(135deg, #00ffc8 0%, #00bfa5 100%);
            color: #0a0e17;
        }

        .btn-military-primary:hover {
            box-shadow: 0 0 18px rgba(0, 255, 200, 0.4);
            transform: translateY(-1px);
            color: #0a0e17;
        }

        .btn-military-secondary {
            background: rgba(255, 255, 255, 0.08);
            color: #ffffff;
            border: 1px solid rgba(255, 255, 255, 0.15);
        }

        .btn-military-secondary:hover {
            background: rgba(255, 255, 255, 0.15);
            color: #ffffff;
        }

        /* ===== TABLAS TÁCTICAS ===== */
        .table-responsive-military {
            border-radius: 14px;
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
            border: 1px solid rgba(255, 255, 255, 0.08);
            background: rgba(10, 14, 23, 0.4);
            width: 100%;
            max-width: 100%;
            margin-bottom: 12px;
        }

        .table-military {
            width: 100%;
            min-width: 720px;
            margin-bottom: 0;
            color: #ffffff;
            border-collapse: collapse;
        }

        .table-military th {
            background: rgba(30, 41, 59, 0.9);
            color: #00ffc8;
            font-weight: 600;
            font-size: 0.85rem;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            padding: 14px 16px;
            border-bottom: 1px solid rgba(0, 255, 200, 0.2);
            white-space: nowrap;
        }

        .table-military td {
            padding: 14px 16px;
            border-bottom: 1px solid rgba(255, 255, 255, 0.05);
            font-size: 0.9rem;
            vertical-align: middle;
        }

        .table-military td .btn,
        .table-military td .btn-military {
            white-space: nowrap;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }

        .table-military tr:hover td {
            background: rgba(0, 255, 200, 0.03);
        }

        /* ===== BADGES ===== */
        .badge-military {
            padding: 5px 10px;
            border-radius: 8px;
            font-size: 0.78rem;
            font-weight: 600;
            display: inline-flex;
            align-items: center;
            gap: 5px;
            text-transform: uppercase;
            letter-spacing: 0.3px;
        }

        .badge-active { background: rgba(16, 185, 129, 0.15); color: #10b981; border: 1px solid rgba(16, 185, 129, 0.3); }
        .badge-inactive { background: rgba(239, 68, 68, 0.15); color: #ef4444; border: 1px solid rgba(239, 68, 68, 0.3); }
        .badge-online { background: rgba(0, 255, 200, 0.18); color: #00ffc8; border: 1px solid rgba(0, 255, 200, 0.4); box-shadow: 0 0 10px rgba(0, 255, 200, 0.2); }
        .badge-offline { background: rgba(148, 163, 184, 0.12); color: #94a3b8; border: 1px solid rgba(148, 163, 184, 0.25); }
        .badge-role-admin { background: rgba(212, 175, 55, 0.15); color: #d4af37; border: 1px solid rgba(212, 175, 55, 0.35); }
        .badge-role-guard { background: rgba(59, 130, 246, 0.15); color: #60a5fa; border: 1px solid rgba(59, 130, 246, 0.35); }
        .badge-duration { background: rgba(99, 102, 241, 0.15); color: #a5b4fc; border: 1px solid rgba(99, 102, 241, 0.3); font-family: monospace; font-size: 0.85rem; }

        .pulse-dot {
            width: 8px;
            height: 8px;
            background-color: #00ffc8;
            border-radius: 50%;
            display: inline-block;
            box-shadow: 0 0 0 0 rgba(0, 255, 200, 0.7);
            animation: pulse 1.8s infinite;
        }

        @keyframes pulse {
            0% { transform: scale(0.95); box-shadow: 0 0 0 0 rgba(0, 255, 200, 0.7); }
            70% { transform: scale(1); box-shadow: 0 0 0 8px rgba(0, 255, 200, 0); }
            100% { transform: scale(0.95); box-shadow: 0 0 0 0 rgba(0, 255, 200, 0); }
        }

        /* ===== MODAL MILITAR ===== */
        .modal-military-content {
            background: #0d131f;
            border: 1.5px solid rgba(0, 255, 200, 0.3);
            border-radius: 20px;
            box-shadow: 0 25px 80px rgba(0, 0, 0, 0.8);
            color: #ffffff;
        }

        .modal-military-header {
            border-bottom: 1px solid rgba(255, 255, 255, 0.08);
            padding: 18px 24px;
            background: rgba(30, 41, 59, 0.5);
        }

        .modal-military-footer {
            border-top: 1px solid rgba(255, 255, 255, 0.08);
            padding: 16px 24px;
        }

        /* ===== MEDIA QUERIES RESPONSIVE ===== */
        @media (max-width: 768px) {
            .panel-header {
                flex-direction: column;
                align-items: stretch;
                padding: 18px 20px;
                gap: 14px;
            }

            .panel-header #btnAbrirModalNuevo {
                width: 100%;
                justify-content: center;
            }

            .military-tabs {
                padding: 0 10px;
                gap: 6px;
            }

            .military-tab-btn {
                flex-shrink: 0;
                padding: 12px 16px;
                font-size: 0.88rem;
            }

            .tab-content-section {
                padding: 16px 14px;
            }

            .filter-toolbar {
                padding: 14px 16px;
                flex-direction: column;
                align-items: stretch;
                gap: 10px;
            }

            .filter-toolbar > div {
                width: 100% !important;
                min-width: 100% !important;
            }

            .filter-toolbar > div:last-child {
                display: flex;
                gap: 10px;
            }

            .filter-toolbar .btn-military {
                flex: 1;
                justify-content: center;
            }

            .kpi-grid {
                grid-template-columns: 1fr;
                gap: 12px;
            }
        }

        @media (max-width: 576px) {
            .panel-title h2 {
                font-size: 1.25rem;
            }

            .modal-military-footer {
                flex-direction: column;
                gap: 10px;
            }

            .modal-military-footer .btn,
            .modal-military-footer .btn-military {
                width: 100%;
                justify-content: center;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="hfTabActivo" runat="server" Value="usuarios" ClientIDMode="Static" />

    <div class="admin-users-container">
        <!-- TARJETA PRINCIPAL -->
        <div class="glass-panel">
            <div class="panel-header">
                <div class="panel-title">
                    <i class="bi bi-shield-lock-fill"></i>
                    <div>
                        <h2>Panel de Administración y Control de Usuarios</h2>
                        <p>Gestión de cuentas, perfiles de seguridad y monitoreo de actividad del batallón</p>
                    </div>
                </div>

                <div>
                    <asp:Button ID="btnAbrirModalNuevo" runat="server" CssClass="btn-military btn-military-primary"
                        Text="+ Registrar Nuevo Usuario" OnClick="btnAbrirModalNuevo_Click" />
                </div>
            </div>

            <!-- NAVEGACIÓN POR PESTAÑAS -->
            <div class="military-tabs">
                <button type="button" id="btnTabUsuarios" class="military-tab-btn active"
                    onclick="cambiarPestana('usuarios')">
                    <i class="bi bi-people-fill"></i> Directorio de Usuarios Activos
                </button>
                <button type="button" id="btnTabInactivos" class="military-tab-btn"
                    onclick="cambiarPestana('inactivos')">
                    <i class="bi bi-person-x-fill text-danger"></i> Cuentas Desactivadas
                    <span id="badgeInactivosCount" runat="server" class="badge rounded-pill bg-danger ms-1">0</span>
                </button>
                <button type="button" id="btnTabActividad" class="military-tab-btn"
                    onclick="cambiarPestana('actividad')">
                    <i class="bi bi-clock-history"></i> Monitor de Tiempo de Actividad
                </button>
            </div>

            <!-- CONTENIDO PESTAÑA 1: GESTIÓN DE USUARIOS ACTIVOS -->
            <div id="tabUsuarios" class="tab-content-section">
                <!-- TOOLBAR DE FILTROS -->
                <div class="filter-toolbar">
                    <div style="flex: 1; min-width: 220px;">
                        <asp:TextBox ID="txtBuscarUsuario" runat="server" CssClass="form-control form-control-military"
                            placeholder="Buscar usuario activo por nombre o correo..." />
                    </div>

                    <div style="min-width: 180px;">
                        <asp:DropDownList ID="ddlFiltroRol" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Todos los roles --" Value="0" />
                        </asp:DropDownList>
                    </div>

                    <div>
                        <asp:Button ID="btnBuscarUsuarios" runat="server" CssClass="btn-military btn-military-primary"
                            Text="Buscar" OnClick="btnBuscarUsuarios_Click" />
                        <asp:Button ID="btnLimpiarUsuarios" runat="server" CssClass="btn-military btn-military-secondary"
                            Text="Limpiar" OnClick="btnLimpiarUsuarios_Click" />
                    </div>
                </div>

                <!-- TABLA DE USUARIOS ACTIVOS -->
                <div class="table-responsive table-responsive-military">
                    <asp:ListView ID="lvUsuarios" runat="server" OnItemCommand="lvUsuarios_ItemCommand" OnItemDataBound="lvUsuarios_ItemDataBound">
                        <LayoutTemplate>
                            <table class="table-military">
                                <thead>
                                    <tr>
                                        <th>ID</th>
                                        <th>Usuario / Nombre</th>
                                        <th>Correo Electrónico</th>
                                        <th>Rol Militar / Sistema</th>
                                        <th>Estado</th>
                                        <th>Último Acceso</th>
                                        <th style="text-align: right;">Acciones</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr id="itemPlaceholder" runat="server"></tr>
                                </tbody>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><span style="color: rgba(255,255,255,0.4); font-family: monospace;">#<%# Eval("Id") %></span></td>
                                <td>
                                    <div style="display: flex; align-items: center; gap: 10px;">
                                        <div style="width: 34px; height: 34px; border-radius: 50%; background: rgba(0, 255, 200, 0.1); border: 1px solid rgba(0, 255, 200, 0.25); display: flex; align-items: center; justify-content: center; color: #00ffc8; font-weight: 700;">
                                            <%# ObtenerInicial(Eval("Nombre")) %>
                                        </div>
                                        <div>
                                            <strong><%# Eval("Nombre") %></strong>
                                        </div>
                                    </div>
                                </td>
                                <td><%# Eval("Email") %></td>
                                <td>
                                    <span class="<%# ObtenerClaseBadgeRol(Eval("Rol")) %>">
                                        <i class="bi bi-person-badge"></i> <%# ObtenerNombreRol(Eval("Rol")) %>
                                    </span>
                                </td>
                                <td>
                                    <span class="<%# ObtenerClaseBadgeEstado(Eval("Activo")) %>">
                                        <%# ObtenerTextoEstado(Eval("Activo")) %>
                                    </span>
                                </td>
                                <td>
                                    <%# FormatearUltimoAcceso(Eval("UltimoAcceso")) %>
                                </td>
                                <td style="text-align: right;">
                                    <a href='EditarUsuario.aspx?id=<%# Eval("Id") %>' class="btn btn-sm btn-outline-info me-1" title="Editar usuario en módulo independiente">
                                        <i class="bi bi-pencil-square"></i> Editar
                                    </a>

                                    <asp:LinkButton ID="btnToggleEstado" runat="server"
                                        CommandName="ToggleEstado" CommandArgument='<%# Eval("Id") %>' />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <div style="padding: 40px; text-align: center; color: rgba(255,255,255,0.5);">
                                <i class="bi bi-people" style="font-size: 3rem; display: block; margin-bottom: 12px;"></i>
                                No se encontraron usuarios activos con los criterios de búsqueda seleccionados.
                            </div>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>

            <!-- CONTENIDO PESTAÑA 2: CUENTAS DESACTIVADAS Y REACTIVACIÓN -->
            <div id="tabInactivos" class="tab-content-section" style="display:none;">
                <div class="alert alert-dark d-flex align-items-center mb-3" style="background: rgba(239, 68, 68, 0.1); border: 1px solid rgba(239, 68, 68, 0.3); border-radius: 12px; padding: 14px 20px; color: #fca5a5;">
                    <i class="bi bi-shield-exclamation fs-3 me-3 text-danger"></i>
                    <div>
                        <strong>Centro de Reactivación de Cuentas:</strong> Los siguientes usuarios se encuentran inactivos y tienen revocado el acceso al sistema. Puede reactivarlos de forma inmediata haciendo clic en <strong>Reactivar Acceso</strong>.
                    </div>
                </div>

                <!-- TOOLBAR DE FILTROS INACTIVOS -->
                <div class="filter-toolbar">
                    <div style="flex: 1; min-width: 220px;">
                        <asp:TextBox ID="txtBuscarInactivo" runat="server" CssClass="form-control form-control-military"
                            placeholder="Buscar en cuentas desactivadas..." />
                    </div>

                    <div style="min-width: 180px;">
                        <asp:DropDownList ID="ddlFiltroRolInactivo" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Todos los roles --" Value="0" />
                        </asp:DropDownList>
                    </div>

                    <div>
                        <asp:Button ID="btnBuscarInactivos" runat="server" CssClass="btn-military btn-military-primary"
                            Text="Buscar" OnClick="btnBuscarInactivos_Click" />
                        <asp:Button ID="btnLimpiarInactivos" runat="server" CssClass="btn-military btn-military-secondary"
                            Text="Limpiar" OnClick="btnLimpiarInactivos_Click" />
                    </div>
                </div>

                <!-- TABLA DE USUARIOS DESACTIVADOS -->
                <div class="table-responsive table-responsive-military">
                    <asp:ListView ID="lvUsuariosInactivos" runat="server" OnItemCommand="lvUsuariosInactivos_ItemCommand">
                        <LayoutTemplate>
                            <table class="table-military">
                                <thead>
                                    <tr>
                                        <th>ID</th>
                                        <th>Usuario / Nombre</th>
                                        <th>Correo Electrónico</th>
                                        <th>Rol Militar</th>
                                        <th>Estado</th>
                                        <th>Último Acceso</th>
                                        <th style="text-align: right;">Acciones de Reactivación</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr id="itemPlaceholder" runat="server"></tr>
                                </tbody>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><span style="color: rgba(255,255,255,0.4); font-family: monospace;">#<%# Eval("Id") %></span></td>
                                <td>
                                    <div style="display: flex; align-items: center; gap: 10px;">
                                        <div style="width: 34px; height: 34px; border-radius: 50%; background: rgba(239, 68, 68, 0.15); border: 1px solid rgba(239, 68, 68, 0.35); display: flex; align-items: center; justify-content: center; color: #f87171; font-weight: 700;">
                                            <%# ObtenerInicial(Eval("Nombre")) %>
                                        </div>
                                        <div>
                                            <strong style="color: #cbd5e1;"><%# Eval("Nombre") %></strong>
                                        </div>
                                    </div>
                                </td>
                                <td style="color: #94a3b8;"><%# Eval("Email") %></td>
                                <td>
                                    <span class="<%# ObtenerClaseBadgeRol(Eval("Rol")) %>">
                                        <i class="bi bi-person-badge"></i> <%# ObtenerNombreRol(Eval("Rol")) %>
                                    </span>
                                </td>
                                <td>
                                    <span class="badge bg-danger" style="padding: 6px 12px; font-weight: 600; letter-spacing: 0.5px;">
                                        <i class="bi bi-person-x-fill me-1"></i> DESACTIVADO
                                    </span>
                                </td>
                                <td>
                                    <%# FormatearUltimoAcceso(Eval("UltimoAcceso")) %>
                                </td>
                                <td style="text-align: right;">
                                    <a href='EditarUsuario.aspx?id=<%# Eval("Id") %>' class="btn btn-sm btn-outline-info me-2" title="Editar datos en módulo independiente">
                                        <i class="bi bi-pencil-square"></i> Editar
                                    </a>

                                    <asp:LinkButton ID="btnReactivarUsuario" runat="server" CssClass="btn btn-sm btn-success"
                                        CommandName="Reactivar" CommandArgument='<%# Eval("Id") %>' ToolTip="Reactivar y habilitar acceso al sistema"
                                        OnClientClick="return confirm('¿Está seguro de reactivar el acceso de este usuario? Podrá volver a iniciar sesión.');">
                                        <i class="bi bi-check-circle-fill me-1"></i> Reactivar Acceso
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <div style="padding: 40px; text-align: center; color: rgba(255,255,255,0.5);">
                                <i class="bi bi-shield-check" style="font-size: 3rem; display: block; margin-bottom: 12px; color: #00ffc8;"></i>
                                No hay cuentas desactivadas. Todos los usuarios del sistema se encuentran activos y habilitados.
                            </div>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>

            <!-- CONTENIDO PESTAÑA 3: MONITOR DE TIEMPO DE ACTIVIDAD -->
            <div id="tabActividad" class="tab-content-section" style="display:none;">
                <!-- METRICAS / KPIS SUPERIORES -->
                <div class="kpi-grid">
                    <div class="kpi-card">
                        <div class="kpi-icon blue">
                            <i class="bi bi-people"></i>
                        </div>
                        <div class="kpi-data">
                            <h3 id="lblKpiTotalUsuarios" runat="server">0</h3>
                            <p>Total Cuentas</p>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon green">
                            <i class="bi bi-check-circle"></i>
                        </div>
                        <div class="kpi-data">
                            <h3 id="lblKpiActivos" runat="server">0</h3>
                            <p>Usuarios Habilitados</p>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon cyan">
                            <i class="bi bi-broadcast"></i>
                        </div>
                        <div class="kpi-data">
                            <h3 id="lblKpiEnLinea" runat="server">0</h3>
                            <p><span class="pulse-dot me-1"></span> En Línea Ahora</p>
                        </div>
                    </div>

                    <div class="kpi-card">
                        <div class="kpi-icon gold">
                            <i class="bi bi-clock-history"></i>
                        </div>
                        <div class="kpi-data">
                            <h3 id="lblKpiSesionesHoy" runat="server">0</h3>
                            <p>Sesiones Hoy</p>
                        </div>
                    </div>
                </div>

                <!-- FILTROS DE ACTIVIDAD -->
                <div class="filter-toolbar">
                    <div style="flex: 1; min-width: 180px;">
                        <asp:TextBox ID="txtFiltroActividad" runat="server" CssClass="form-control form-control-military"
                            placeholder="Filtrar por usuario / correo..." />
                    </div>

                    <div style="min-width: 160px;">
                        <asp:DropDownList ID="ddlFiltroRolActividad" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Todos los roles --" Value="0" />
                        </asp:DropDownList>
                    </div>

                    <div style="min-width: 160px;">
                        <asp:DropDownList ID="ddlFiltroEstadoSesion" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="Todas las sesiones" Value="" />
                            <asp:ListItem Text="Solo En Línea" Value="EN_LINEA" />
                            <asp:ListItem Text="Finalizadas" Value="FINALIZADA" />
                        </asp:DropDownList>
                    </div>

                    <div style="display: flex; align-items: center; gap: 8px;">
                        <asp:TextBox ID="txtFechaDesde" runat="server" TextMode="Date" CssClass="form-control form-control-military" ToolTip="Desde" />
                        <span style="color: rgba(255,255,255,0.4);">-</span>
                        <asp:TextBox ID="txtFechaHasta" runat="server" TextMode="Date" CssClass="form-control form-control-military" ToolTip="Hasta" />
                    </div>

                    <div>
                        <asp:Button ID="btnFiltrarActividad" runat="server" CssClass="btn-military btn-military-primary"
                            Text="Filtrar" OnClick="btnFiltrarActividad_Click" />
                        <asp:Button ID="btnLimpiarActividad" runat="server" CssClass="btn-military btn-military-secondary"
                            Text="Restablecer" OnClick="btnLimpiarActividad_Click" />
                    </div>
                </div>

                <!-- LISTA DE TIEMPO DE ACTIVIDAD -->
                <div class="table-responsive table-responsive-military">
                    <asp:ListView ID="lvActividad" runat="server">
                        <LayoutTemplate>
                            <table class="table-military">
                                <thead>
                                    <tr>
                                        <th>Usuario</th>
                                        <th>Rol</th>
                                        <th>IP de Conexión</th>
                                        <th>Inicio de Sesión</th>
                                        <th>Cierre / Fin</th>
                                        <th>Tiempo de Actividad</th>
                                        <th>Estado</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr id="itemPlaceholder" runat="server"></tr>
                                </tbody>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <strong><%# Eval("NombreUsuario") %></strong>
                                    <div style="font-size: 0.8rem; color: rgba(255,255,255,0.5);"><%# Eval("Email") %></div>
                                </td>
                                <td>
                                    <span class="<%# ObtenerClaseBadgeRolActividad(Eval("RolNombre")) %>">
                                        <%# Eval("RolNombre") %>
                                    </span>
                                </td>
                                <td><span style="font-family: monospace; color: #a5b4fc;"><%# Eval("IpEquipo") %></span></td>
                                <td><%# FormatearFecha(Eval("FechaInicio")) %></td>
                                <td>
                                    <%# FormatearFechaFin(Eval("FechaFin")) %>
                                </td>
                                <td>
                                    <span class="badge-military badge-duration">
                                        <i class="bi bi-stopwatch"></i> <%# Eval("TiempoActividadFormateado") %>
                                    </span>
                                </td>
                                <td>
                                    <span class="<%# ObtenerClaseBadgeSesion(Eval("EstaEnLinea")) %>">
                                        <%# Eval("EstadoSesionTexto") %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <div style="padding: 40px; text-align: center; color: rgba(255,255,255,0.5);">
                                <i class="bi bi-clock-history" style="font-size: 3rem; display: block; margin-bottom: 12px;"></i>
                                No hay registros de sesiones ni actividad para los filtros indicados.
                            </div>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL BOOTSTRAP PARA REGISTRO Y EDICIÓN DE USUARIO -->
    <div class="modal fade" id="modalUsuarioForm" tabindex="-1" aria-labelledby="modalUsuarioLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content modal-military-content">
                <div class="modal-military-header d-flex justify-content-between align-items-center">
                    <h5 class="modal-title m-0" id="modalUsuarioLabel">
                        <i class="bi bi-person-gear text-info me-2"></i>
                        <asp:Label ID="lblTituloModal" runat="server" Text="Registrar Usuario" />
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body p-4">
                    <asp:HiddenField ID="hfIdUsuarioEdit" runat="server" Value="0" />

                    <div class="mb-3">
                        <label class="form-label text-light">Nombre Completo <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtModalNombre" runat="server" CssClass="form-control form-control-military" placeholder="Ej: Mayor Carlos Rodríguez" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label text-light">Correo Electrónico <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtModalEmail" runat="server" TextMode="Email" CssClass="form-control form-control-military" placeholder="ejemplo@batallon.mil.co" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label text-light">Rol del Sistema <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlModalRol" runat="server" CssClass="form-select form-select-military">
                            <asp:ListItem Text="-- Seleccione Rol --" Value="0" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label text-light">
                            Contraseña
                            <asp:Label ID="lblAyudaClave" runat="server" CssClass="text-warning small" Text="(Mínimo 6 caracteres)" />
                        </label>
                        <asp:TextBox ID="txtModalClave" runat="server" TextMode="Password" CssClass="form-control form-control-military" placeholder="••••••••" />
                        <small class="text-muted d-block mt-1" id="smallClaveAviso" runat="server">
                            Para nuevos usuarios es requerida. Al editar, dejar en blanco si no desea modificarla.
                        </small>
                    </div>

                    <div class="form-check form-switch mt-3">
                        <asp:CheckBox ID="chkModalActivo" runat="server" CssClass="form-check-input" Checked="true" ClientIDMode="Static" />
                        <label class="form-check-label text-light" for="chkModalActivo">Usuario Habilitado / Activo</label>
                    </div>
                </div>
                <div class="modal-military-footer d-flex justify-content-end gap-2">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardarUsuario" runat="server" CssClass="btn-military btn-military-primary"
                        Text="Guardar Usuario" OnClick="btnGuardarUsuario_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function cambiarPestana(tabName) {
            var hf = document.getElementById('hfTabActivo');
            if (hf) hf.value = tabName;
            
            var tabU = document.getElementById('tabUsuarios');
            var tabI = document.getElementById('tabInactivos');
            var tabA = document.getElementById('tabActividad');
            var btnU = document.getElementById('btnTabUsuarios');
            var btnI = document.getElementById('btnTabInactivos');
            var btnA = document.getElementById('btnTabActividad');

            if (tabU) tabU.style.display = (tabName === 'usuarios') ? 'block' : 'none';
            if (tabI) tabI.style.display = (tabName === 'inactivos') ? 'block' : 'none';
            if (tabA) tabA.style.display = (tabName === 'actividad') ? 'block' : 'none';

            if (btnU) btnU.classList.toggle('active', tabName === 'usuarios');
            if (btnI) btnI.classList.toggle('active', tabName === 'inactivos');
            if (btnA) btnA.classList.toggle('active', tabName === 'actividad');
        }

        document.addEventListener('DOMContentLoaded', function() {
            var hf = document.getElementById('hfTabActivo');
            if (hf && hf.value) {
                cambiarPestana(hf.value);
            }
        });

        function abrirModalUsuario() {
            var modalEl = document.getElementById('modalUsuarioForm');
            var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
            modal.show();
        }

        function cerrarModalUsuario() {
            var modalEl = document.getElementById('modalUsuarioForm');
            var modal = bootstrap.Modal.getInstance(modalEl);
            if (modal) {
                modal.hide();
            }
        }
    </script>
</asp:Content>
