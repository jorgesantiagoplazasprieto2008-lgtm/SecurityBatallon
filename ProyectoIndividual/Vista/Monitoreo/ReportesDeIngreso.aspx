<%@ Page Title="Reportes de Acceso" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ReportesDeIngreso.aspx.cs" Inherits="ProyectoIndividual.Vista.Monitoreo.ReportesDeIngreso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    
    <style>
        /* ===== CONTENEDOR PRINCIPAL ===== */
        .reportes-container {
            padding: 20px 0;
            animation: fadeInUp 0.6s ease;
        }

        /* ===== TARJETA PRINCIPAL ===== */
        .access-card {
            background: rgba(255, 255, 255, 0.03);
            border: 1px solid rgba(255, 255, 255, 0.06);
            border-radius: 25px;
            backdrop-filter: blur(15px);
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.4);
            overflow: hidden;
            transition: all 0.3s ease;
            margin-bottom: 30px;
        }

        .access-card:hover {
            border-color: rgba(0, 255, 200, 0.1);
            box-shadow: 0 25px 70px rgba(0, 0, 0, 0.5);
        }

        /* ===== ENCABEZADO ===== */
        .access-header {
            background: rgba(0, 255, 200, 0.05);
            padding: 20px 30px;
            border-bottom: 2px solid rgba(0, 255, 200, 0.1);
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 10px;
        }

        .access-header h4 {
            color: #ffffff;
            font-weight: 700;
            font-size: 1.3rem;
            margin: 0;
            letter-spacing: 2px;
        }

        .access-header h4 i {
            color: #00ffc8;
            margin-right: 12px;
        }

        .access-header .header-badge {
            background: rgba(0, 255, 200, 0.1);
            color: #00ffc8;
            padding: 5px 15px;
            border-radius: 50px;
            font-size: 0.7rem;
            font-weight: 600;
            letter-spacing: 1px;
            border: 1px solid rgba(0, 255, 200, 0.1);
        }

        .access-header small {
            color: rgba(255, 255, 255, 0.4);
            font-size: 0.85rem;
        }

        /* ===== FILTROS ===== */
        .filtros-panel {
            background: rgba(255, 255, 255, 0.02);
            border: 1px solid rgba(255, 255, 255, 0.05);
            border-radius: 18px;
            padding: 20px;
            margin-bottom: 25px;
        }

        .form-label-military {
            color: rgba(255, 255, 255, 0.6);
            font-weight: 600;
            font-size: 0.8rem;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 8px;
        }

        .form-control-military {
            background: rgba(255, 255, 255, 0.05) !important;
            border: 2px solid rgba(255, 255, 255, 0.06) !important;
            color: #ffffff !important;
            border-radius: 12px !important;
            padding: 12px 18px !important;
            font-size: 0.95rem !important;
            transition: all 0.3s ease !important;
        }

        .form-control-military:focus {
            background: rgba(255, 255, 255, 0.08) !important;
            border-color: #00ffc8 !important;
            box-shadow: 0 0 30px rgba(0, 255, 200, 0.05) !important;
            color: #ffffff !important;
        }

        .form-control-military::placeholder {
            color: rgba(255, 255, 255, 0.2) !important;
        }

        .form-select-military {
            background: rgba(255, 255, 255, 0.05) !important;
            border: 2px solid rgba(255, 255, 255, 0.06) !important;
            color: #ffffff !important;
            border-radius: 12px !important;
            padding: 12px 18px !important;
            font-size: 0.95rem !important;
            transition: all 0.3s ease !important;
        }

        .form-select-military:focus {
            background: rgba(255, 255, 255, 0.08) !important;
            border-color: #00ffc8 !important;
            box-shadow: 0 0 30px rgba(0, 255, 200, 0.05) !important;
            color: #ffffff !important;
        }

        .form-select-military option {
            background-color: #1a1a2e !important;
            color: #ffffff !important;
        }

        /* ===== BOTONES ===== */
        .btn-military-primary {
            background: linear-gradient(135deg, #00ffc8, #00b894);
            border: none;
            color: #0a0e17;
            font-weight: 700;
            padding: 12px 30px;
            border-radius: 50px;
            transition: all 0.3s ease;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-size: 0.85rem;
        }

        .btn-military-primary:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 35px rgba(0, 255, 200, 0.3);
            color: #0a0e17;
        }

        .btn-military-primary i {
            margin-right: 8px;
        }

        .btn-military-outline {
            background: transparent;
            border: 2px solid rgba(0, 255, 200, 0.3);
            color: #00ffc8;
            font-weight: 600;
            padding: 10px 25px;
            border-radius: 50px;
            transition: all 0.3s ease;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-size: 0.8rem;
        }

        .btn-military-outline:hover {
            background: rgba(0, 255, 200, 0.1);
            border-color: #00ffc8;
            color: #00ffc8;
            transform: translateY(-2px);
        }

        .btn-military-outline i {
            margin-right: 8px;
        }

        .btn-military-tab {
            background: transparent;
            border: 2px solid rgba(255, 255, 255, 0.06);
            color: rgba(255, 255, 255, 0.6);
            font-weight: 600;
            padding: 10px 25px;
            border-radius: 50px;
            transition: all 0.3s ease;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-size: 0.8rem;
            cursor: pointer;
        }

        .btn-military-tab:hover {
            background: rgba(0, 255, 200, 0.05);
            border-color: rgba(0, 255, 200, 0.2);
            color: #00ffc8;
        }

        .btn-military-tab.active {
            background: rgba(0, 255, 200, 0.1);
            border-color: #00ffc8;
            color: #00ffc8;
        }

        /* ===== TARJETAS DE ESTADÍSTICAS ===== */
        .stat-card {
            background: rgba(255, 255, 255, 0.03);
            border: 1px solid rgba(255, 255, 255, 0.06);
            border-radius: 18px;
            padding: 20px;
            text-align: center;
            height: 100%;
            transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
            backdrop-filter: blur(15px);
        }

        .stat-card:hover {
            transform: translateY(-5px);
            border-color: rgba(0, 255, 200, 0.2);
            box-shadow: 0 15px 40px rgba(0, 0, 0, 0.3);
        }

        .stat-card .stat-icon {
            font-size: 2.5rem;
            color: #00ffc8;
            margin-bottom: 10px;
            display: block;
        }

        .stat-card .stat-number {
            font-size: 2.5rem;
            font-weight: 800;
            color: #ffffff;
            line-height: 1.2;
        }

        .stat-card .stat-label {
            color: rgba(255, 255, 255, 0.5);
            font-size: 0.8rem;
            text-transform: uppercase;
            letter-spacing: 2px;
            font-weight: 600;
        }

        .stat-card .stat-trend {
            display: inline-block;
            font-size: 0.7rem;
            padding: 2px 12px;
            border-radius: 50px;
            margin-top: 8px;
            font-weight: 600;
        }

        .stat-card .stat-trend.up {
            background: rgba(0, 255, 200, 0.15);
            color: #00ffc8;
        }

        .stat-card .stat-trend.down {
            background: rgba(255, 107, 107, 0.15);
            color: #ff6b6b;
        }

        /* ===== GRÁFICOS ===== */
        .chart-container {
            background: rgba(255, 255, 255, 0.02);
            border: 1px solid rgba(255, 255, 255, 0.05);
            border-radius: 18px;
            padding: 20px;
            height: 100%;
            position: relative;
        }

        .chart-container canvas {
            max-height: 300px;
            max-width: 100%;
        }

        .chart-title {
            color: rgba(255, 255, 255, 0.7);
            font-weight: 600;
            font-size: 0.9rem;
            letter-spacing: 1px;
            margin-bottom: 15px;
        }

        .chart-title i {
            color: #00ffc8;
            margin-right: 8px;
        }

        /* ===== TABLAS ===== */
        .table-military {
            color: #ffffff !important;
            background: transparent !important;
            margin-bottom: 0;
        }

        .table-military thead th {
            background: rgba(0, 255, 200, 0.05) !important;
            color: #00ffc8 !important;
            border-bottom: 2px solid rgba(0, 255, 200, 0.1) !important;
            text-align: center;
            vertical-align: middle;
            font-weight: 600;
            letter-spacing: 1px;
            text-transform: uppercase;
            font-size: 0.75rem;
            padding: 12px 15px;
        }

        .table-military tbody td {
            color: rgba(255, 255, 255, 0.8) !important;
            background: rgba(255, 255, 255, 0.02) !important;
            border-bottom: 1px solid rgba(255, 255, 255, 0.03) !important;
            vertical-align: middle;
            padding: 10px 15px;
            font-size: 0.9rem;
        }

        .table-military tbody tr:hover td {
            background: rgba(0, 255, 200, 0.05) !important;
        }

        .table-military .status-badge {
            padding: 3px 12px;
            border-radius: 50px;
            font-size: 0.7rem;
            font-weight: 600;
            letter-spacing: 1px;
        }

        .table-military .status-badge.entrada {
            background: rgba(0, 255, 200, 0.15);
            color: #00ffc8;
            border: 1px solid rgba(0, 255, 200, 0.1);
        }

        .table-military .status-badge.salida {
            background: rgba(255, 107, 107, 0.15);
            color: #ff6b6b;
            border: 1px solid rgba(255, 107, 107, 0.1);
        }

        .table-military .status-badge.activo {
            background: rgba(0, 255, 200, 0.15);
            color: #00ffc8;
            border: 1px solid rgba(0, 255, 200, 0.1);
        }

        .table-military .status-badge.inactivo {
            background: rgba(255, 107, 107, 0.15);
            color: #ff6b6b;
            border: 1px solid rgba(255, 107, 107, 0.1);
        }

        /* ===== PAGINACIÓN ===== */
        .pagination-military {
            display: flex;
            justify-content: center;
            gap: 5px;
            margin-top: 15px;
        }

        .pagination-military .page-link {
            background: rgba(255, 255, 255, 0.05);
            border: 1px solid rgba(255, 255, 255, 0.06);
            color: rgba(255, 255, 255, 0.6);
            padding: 8px 14px;
            border-radius: 8px;
            transition: all 0.3s ease;
            text-decoration: none;
        }

        .pagination-military .page-link:hover {
            background: rgba(0, 255, 200, 0.1);
            border-color: rgba(0, 255, 200, 0.2);
            color: #00ffc8;
        }

        .pagination-military .page-link.active {
            background: rgba(0, 255, 200, 0.15);
            border-color: #00ffc8;
            color: #00ffc8;
        }

        /* ===== RESPONSIVE ===== */
        @media (max-width: 992px) {
            .access-header {
                flex-direction: column;
                text-align: center;
                padding: 15px 20px;
            }

            .access-header h4 {
                font-size: 1.1rem;
            }

            .stat-card .stat-number {
                font-size: 2rem;
            }
        }

        @media (max-width: 768px) {
            .reportes-container {
                padding: 10px 0;
            }

            .access-header {
                padding: 12px 15px;
            }

            .access-header h4 {
                font-size: 0.95rem;
            }

            .stat-card {
                padding: 15px;
            }

            .stat-card .stat-number {
                font-size: 1.8rem;
            }

            .stat-card .stat-icon {
                font-size: 2rem;
            }

            .table-military {
                font-size: 0.8rem;
            }

            .table-military thead th,
            .table-military tbody td {
                padding: 8px 10px;
            }

            .chart-container {
                padding: 15px;
            }

            .chart-container canvas {
                max-height: 200px;
            }
        }

        @media (max-width: 576px) {
            .access-header h4 {
                font-size: 0.85rem;
            }

            .stat-card .stat-number {
                font-size: 1.5rem;
            }

            .table-military {
                font-size: 0.7rem;
            }

            .table-military thead th,
            .table-military tbody td {
                padding: 5px 8px;
            }

            .chart-container canvas {
                max-height: 150px;
            }
        }

        /* ===== ANIMACIONES ===== */
        @keyframes fadeInUp {
            from {
                opacity: 0;
                transform: translateY(30px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .fade-in {
            animation: fadeInUp 0.6s ease forwards;
        }

        /* ===== SCROLLBAR ===== */
        .table-container::-webkit-scrollbar {
            height: 6px;
        }

        .table-container::-webkit-scrollbar-track {
            background: rgba(255, 255, 255, 0.05);
            border-radius: 10px;
        }

        .table-container::-webkit-scrollbar-thumb {
            background: #00ffc8;
            border-radius: 10px;
        }

        .table-container {
            overflow-x: auto;
            border-radius: 12px;
        }

        /* ===== ESTADO VACÍO ===== */
        .empty-state {
            text-align: center;
            padding: 40px 20px;
            color: rgba(255, 255, 255, 0.3);
        }

        .empty-state i {
            font-size: 3rem;
            display: block;
            margin-bottom: 15px;
            color: rgba(255, 255, 255, 0.1);
        }

        .empty-state p {
            font-size: 0.9rem;
            margin: 0;
        }

        /* ===== TABS ===== */
        .tab-content {
            display: none;
        }

        .tab-content.active {
            display: block;
        }

        .nav-tabs-military {
            display: flex;
            gap: 10px;
            padding: 0 20px 20px 20px;
            flex-wrap: wrap;
            border-bottom: 1px solid rgba(255, 255, 255, 0.05);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container reportes-container">

        <!-- ===== ENCABEZADO ===== -->
        <div class="access-card fade-in">
            <div class="access-header">
                <div>
                    <h4>
                        <i class="fa-solid fa-chart-simple"></i>
                        REPORTES Y ESTADÍSTICAS
                    </h4>
                    <small>Visualización de accesos, personal y vehículos del Batallón</small>
                </div>
                <span class="header-badge">
                    <i class="fa-regular fa-calendar"></i>
                    <asp:Label ID="lblFechaActual" runat="server" Text="Cargando..." />
                </span>
            </div>
        </div>

        <!-- ===== TABS DE NAVEGACIÓN ===== -->
        <div class="access-card fade-in mb-4">
            <div class="nav-tabs-military">
                <asp:LinkButton ID="btnTabAccesos" runat="server" 
                    CssClass="btn btn-military-tab active"
                    OnClick="btnTabAccesos_Click">
                    <i class="fa-solid fa-arrows-rotate"></i> Accesos
                </asp:LinkButton>
                <asp:LinkButton ID="btnTabPersonal" runat="server" 
                    CssClass="btn btn-military-tab"
                    OnClick="btnTabPersonal_Click">
                    <i class="fa-solid fa-users"></i> Personal
                </asp:LinkButton>
                <asp:LinkButton ID="btnTabVehiculos" runat="server" 
                    CssClass="btn btn-military-tab"
                    OnClick="btnTabVehiculos_Click">
                    <i class="fa-solid fa-truck"></i> Vehículos
                </asp:LinkButton>
            </div>
        </div>

        <!-- ============================================================ -->
        <!-- TAB 1: ACCESOS -->
        <!-- ============================================================ -->
        <div id="tabAccesos" class="tab-content active">

            <!-- FILTROS -->
            <div class="access-card fade-in" style="animation-delay: 0.1s;">
                <div class="filtros-panel">
                    <div class="row align-items-end">
                        <div class="col-md-3 mb-3">
                            <label class="form-label-military">
                                <i class="fa-regular fa-calendar-plus"></i> Fecha Inicio
                            </label>
                            <asp:TextBox ID="txtFechaInicio" runat="server"
                                CssClass="form-control-military"
                                TextMode="Date" />
                        </div>

                        <div class="col-md-3 mb-3">
                            <label class="form-label-military">
                                <i class="fa-regular fa-calendar-minus"></i> Fecha Fin
                            </label>
                            <asp:TextBox ID="txtFechaFin" runat="server"
                                CssClass="form-control-military"
                                TextMode="Date" />
                        </div>

                        <div class="col-md-3 mb-3">
                            <label class="form-label-military">
                                <i class="fa-solid fa-filter"></i> Tipo de Acceso
                            </label>
                            <asp:DropDownList ID="ddlTipoAcceso" runat="server"
                                CssClass="form-select-military">
                                <asp:ListItem Text="Todos" Value="" />
                                <asp:ListItem Text="Entrada" Value="ENTRADA" />
                                <asp:ListItem Text="Salida" Value="SALIDA" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-3 mb-3">
                            <div class="d-flex gap-2 flex-wrap">
                                <asp:Button ID="btnFiltrar" runat="server"
                                    CssClass="btn btn-military-primary"
                                    Text="Filtrar"
                                    OnClick="btnFiltrar_Click" />
                                <asp:Button ID="btnLimpiar" runat="server"
                                    CssClass="btn btn-military-outline"
                                    Text="Limpiar"
                                    OnClick="btnLimpiar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- ESTADÍSTICAS -->
            <div class="row g-4 mb-4">
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in" style="animation-delay: 0.2s;">
                        <span class="stat-icon"><i class="fa-solid fa-arrows-rotate"></i></span>
                        <div class="stat-number">
                            <asp:Label ID="lblTotalAccesos" runat="server" Text="0" />
                        </div>
                        <div class="stat-label">Total Accesos</div>
                        <span class="stat-trend up">
                            <i class="fa-solid fa-arrow-up"></i> 
                            <asp:Label ID="lblTrendTotal" runat="server" Text="0%" />
                        </span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in" style="animation-delay: 0.3s;">
                        <span class="stat-icon" style="color: #00ffc8;"><i class="fa-solid fa-sign-in-alt"></i></span>
                        <div class="stat-number">
                            <asp:Label ID="lblEntradas" runat="server" Text="0" />
                        </div>
                        <div class="stat-label">Entradas</div>
                        <span class="stat-trend up">
                            <i class="fa-solid fa-arrow-up"></i> 
                            <asp:Label ID="lblTrendEntradas" runat="server" Text="0%" />
                        </span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in" style="animation-delay: 0.4s;">
                        <span class="stat-icon" style="color: #ff6b6b;"><i class="fa-solid fa-sign-out-alt"></i></span>
                        <div class="stat-number">
                            <asp:Label ID="lblSalidas" runat="server" Text="0" />
                        </div>
                        <div class="stat-label">Salidas</div>
                        <span class="stat-trend down">
                            <i class="fa-solid fa-arrow-down"></i> 
                            <asp:Label ID="lblTrendSalidas" runat="server" Text="0%" />
                        </span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in" style="animation-delay: 0.5s;">
                        <span class="stat-icon"><i class="fa-solid fa-users"></i></span>
                        <div class="stat-number">
                            <asp:Label ID="lblPersonalUnico" runat="server" Text="0" />
                        </div>
                        <div class="stat-label">Personal Único</div>
                        <span class="stat-trend up">
                            <i class="fa-solid fa-arrow-up"></i> 
                            <asp:Label ID="lblTrendPersonal" runat="server" Text="0%" />
                        </span>
                    </div>
                </div>
            </div>

            <!-- GRÁFICOS -->
            <div class="row g-4 mb-4">
                <div class="col-lg-8">
                    <div class="access-card fade-in" style="animation-delay: 0.3s;">
                        <div class="chart-container">
                            <div class="chart-title">
                                <i class="fa-solid fa-chart-bar"></i> Accesos por Día
                            </div>
                            <canvas id="chartAccesosDiarios"></canvas>
                        </div>
                    </div>
                </div>

                <div class="col-lg-4">
                    <div class="access-card fade-in" style="animation-delay: 0.4s;">
                        <div class="chart-container">
                            <div class="chart-title">
                                <i class="fa-solid fa-chart-pie"></i> Distribución de Accesos
                            </div>
                            <canvas id="chartDistribucion"></canvas>
                        </div>
                    </div>
                </div>
            </div>

            <!-- TABLA -->
            <div class="access-card fade-in" style="animation-delay: 0.5s;">
                <div class="access-header">
                    <h5 style="margin: 0; color: #ffffff; font-weight: 600; font-size: 1rem;">
                        <i class="fa-solid fa-list" style="color: #00ffc8; margin-right: 10px;"></i>
                        Registro de Accesos
                    </h5>
                    <span class="header-badge">
                        <i class="fa-regular fa-file-lines"></i>
                        <asp:Label ID="lblTotalRegistros" runat="server" Text="0 registros" />
                    </span>
                </div>
                <div class="card-body p-4">
                    <div class="table-container">
                        <asp:GridView ID="gvAccesos" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-military table-hover"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvAccesos_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="FechaHora" HeaderText="Fecha/Hora" 
                                    DataFormatString="{0:dd/MM/yyyy HH:mm}" HtmlEncode="false">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField DataField="NombreCompleto" HeaderText="Personal" />
                                <asp:BoundField DataField="Documento" HeaderText="Documento" />
                                <asp:BoundField DataField="TipoMovimiento" HeaderText="Tipo">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Unidad" HeaderText="Unidad" />
                                <asp:BoundField DataField="PuntoControl" HeaderText="Punto Control" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="empty-state">
                                    <i class="fa-solid fa-database"></i>
                                    <p>No hay registros de acceso para el período seleccionado</p>
                                </div>
                            </EmptyDataTemplate>
                            <PagerStyle CssClass="pagination-military" />
                            <PagerSettings Mode="NumericFirstLast" 
                                FirstPageText="«" 
                                LastPageText="»" 
                                PageButtonCount="5" />
                        </asp:GridView>
                    </div>
                </div>
            </div>

        </div>

        <!-- ============================================================ -->
        <!-- TAB 2: PERSONAL -->
        <!-- ============================================================ -->
        <div id="tabPersonal" class="tab-content">

            <!-- ESTADÍSTICAS PERSONAL -->
            <div class="row g-4 mb-4">
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon"><i class="fa-solid fa-users"></i></span>
                        <div class="stat-number"><asp:Label ID="lblTotalPersonal" runat="server" Text="0" /></div>
                        <div class="stat-label">Total Personal</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #00ffc8;"><i class="fa-solid fa-user-check"></i></span>
                        <div class="stat-number"><asp:Label ID="lblPersonalActivo" runat="server" Text="0" /></div>
                        <div class="stat-label">Personal Activo</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #ff6b6b;"><i class="fa-solid fa-user-xmark"></i></span>
                        <div class="stat-number"><asp:Label ID="lblPersonalInactivo" runat="server" Text="0" /></div>
                        <div class="stat-label">Personal Inactivo</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #d4af37;"><i class="fa-solid fa-building"></i></span>
                        <div class="stat-number"><asp:Label ID="lblUnidades" runat="server" Text="0" /></div>
                        <div class="stat-label">Unidades</div>
                    </div>
                </div>
            </div>

            <!-- FILTROS PERSONAL -->
            <div class="access-card mb-4">
                <div class="filtros-panel">
                    <div class="row align-items-end">
                        <div class="col-md-9 mb-3">
                            <label class="form-label-military">
                                <i class="fa-solid fa-search"></i> Buscar Personal
                            </label>
                            <asp:TextBox ID="txtFiltroPersonal" runat="server"
                                CssClass="form-control-military"
                                placeholder="Buscar por nombre, documento, correo..." />
                        </div>
                        <div class="col-md-3 mb-3">
                            <div class="d-flex gap-2">
                                <asp:Button ID="btnFiltrarPersonal" runat="server"
                                    CssClass="btn btn-military-primary"
                                    Text="Filtrar"
                                    OnClick="btnFiltrarPersonal_Click" />
                                <asp:Button ID="btnLimpiarFiltroPersonal" runat="server"
                                    CssClass="btn btn-military-outline"
                                    Text="Limpiar"
                                    OnClick="btnLimpiarFiltroPersonal_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- TABLA PERSONAL -->
            <div class="access-card fade-in">
                <div class="access-header">
                    <h5 style="margin:0;color:#ffffff;font-weight:600;font-size:1rem;">
                        <i class="fa-solid fa-list" style="color:#00ffc8;margin-right:10px;"></i>
                        Listado de Personal Registrado
                    </h5>
                    <span class="header-badge">
                        <i class="fa-regular fa-file-lines"></i>
                        <asp:Label ID="lblTotalPersonalRegistros" runat="server" Text="0 registros" />
                    </span>
                </div>
                <div class="card-body p-4">
                    <div class="table-container">
                        <asp:GridView ID="gvPersonal" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-military table-hover"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvPersonal_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="CedulaCivil" HeaderText="Cédula" />
                                <asp:BoundField DataField="CedulaMilitar" HeaderText="Cédula Militar" />
                                <asp:BoundField DataField="NombreCompleto" HeaderText="Nombre" />
                                <asp:BoundField DataField="Correo" HeaderText="Correo" />
                                <asp:BoundField DataField="Unidad" HeaderText="Unidad" />
                                <asp:BoundField DataField="TipoPersonal" HeaderText="Tipo" />
                                <asp:BoundField DataField="Rango" HeaderText="Rango" />
                                <asp:BoundField DataField="Estado" HeaderText="Estado">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="empty-state">
                                    <i class="fa-solid fa-users-slash"></i>
                                    <p>No hay personal registrado</p>
                                </div>
                            </EmptyDataTemplate>
                            <PagerStyle CssClass="pagination-military" />
                            <PagerSettings Mode="NumericFirstLast" 
                                FirstPageText="«" 
                                LastPageText="»" 
                                PageButtonCount="5" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- ============================================================ -->
        <!-- TAB 3: VEHÍCULOS -->
        <!-- ============================================================ -->
        <div id="tabVehiculos" class="tab-content">

            <!-- ESTADÍSTICAS VEHÍCULOS -->
            <div class="row g-4 mb-4">
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon"><i class="fa-solid fa-truck"></i></span>
                        <div class="stat-number"><asp:Label ID="lblTotalVehiculos" runat="server" Text="0" /></div>
                        <div class="stat-label">Total Vehículos</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #00ffc8;"><i class="fa-solid fa-circle-check"></i></span>
                        <div class="stat-number"><asp:Label ID="lblVehiculosActivo" runat="server" Text="0" /></div>
                        <div class="stat-label">Vehículos Activos</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #ff6b6b;"><i class="fa-solid fa-circle-xmark"></i></span>
                        <div class="stat-number"><asp:Label ID="lblVehiculosInactivo" runat="server" Text="0" /></div>
                        <div class="stat-label">Vehículos Inactivos</div>
                    </div>
                </div>
                <div class="col-md-3 col-6">
                    <div class="stat-card fade-in">
                        <span class="stat-icon" style="color: #d4af37;"><i class="fa-solid fa-list"></i></span>
                        <div class="stat-number"><asp:Label ID="lblTiposVehiculos" runat="server" Text="0" /></div>
                        <div class="stat-label">Tipos de Vehículos</div>
                    </div>
                </div>
            </div>

            <!-- FILTROS VEHÍCULOS -->
            <div class="access-card mb-4">
                <div class="filtros-panel">
                    <div class="row align-items-end">
                        <div class="col-md-9 mb-3">
                            <label class="form-label-military">
                                <i class="fa-solid fa-search"></i> Buscar Vehículo
                            </label>
                            <asp:TextBox ID="txtFiltroVehiculo" runat="server"
                                CssClass="form-control-military"
                                placeholder="Buscar por placa, marca, modelo, conductor..." />
                        </div>
                        <div class="col-md-3 mb-3">
                            <div class="d-flex gap-2">
                                <asp:Button ID="btnFiltrarVehiculos" runat="server"
                                    CssClass="btn btn-military-primary"
                                    Text="Filtrar"
                                    OnClick="btnFiltrarVehiculos_Click" />
                                <asp:Button ID="btnLimpiarFiltroVehiculos" runat="server"
                                    CssClass="btn btn-military-outline"
                                    Text="Limpiar"
                                    OnClick="btnLimpiarFiltroVehiculos_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- TABLA VEHÍCULOS -->
            <div class="access-card fade-in">
                <div class="access-header">
                    <h5 style="margin:0;color:#ffffff;font-weight:600;font-size:1rem;">
                        <i class="fa-solid fa-list" style="color:#00ffc8;margin-right:10px;"></i>
                        Listado de Vehículos Registrados
                    </h5>
                    <span class="header-badge">
                        <i class="fa-regular fa-file-lines"></i>
                        <asp:Label ID="lblTotalVehiculosRegistros" runat="server" Text="0 registros" />
                    </span>
                </div>
                <div class="card-body p-4">
                    <div class="table-container">
                        <asp:GridView ID="gvVehiculos" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-military table-hover"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvVehiculos_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="Placa" HeaderText="Placa" />
                                <asp:BoundField DataField="Marca" HeaderText="Marca" />
                                <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                                <asp:BoundField DataField="Color" HeaderText="Color" />
                                <asp:BoundField DataField="Pasajeros" HeaderText="Pasajeros" />
                                <asp:BoundField DataField="TipoVehiculo" HeaderText="Tipo" />
                                <asp:BoundField DataField="ConductorAsignado" HeaderText="Conductor" />
                                <asp:BoundField DataField="Estado" HeaderText="Estado">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="empty-state">
                                    <i class="fa-solid fa-car-side"></i>
                                    <p>No hay vehículos registrados</p>
                                </div>
                            </EmptyDataTemplate>
                            <PagerStyle CssClass="pagination-military" />
                            <PagerSettings Mode="NumericFirstLast" 
                                FirstPageText="«" 
                                LastPageText="»" 
                                PageButtonCount="5" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <!-- ===== OPCIONES DE EXPORTACIÓN ===== -->
        <div class="access-card fade-in mt-4" style="animation-delay: 0.6s;">
            <div class="filtros-panel">
                <div class="row align-items-center">
                    <div class="col-md-8">
                        <label class="form-label-military">
                            <i class="fa-solid fa-file-export"></i> Exportar Reporte
                        </label>
                        <div class="d-flex gap-3 flex-wrap">
                            <asp:Button ID="btnExportarExcel" runat="server"
                                CssClass="btn btn-military-outline"
                                Text="Exportar a Excel"
                                OnClick="btnExportarExcel_Click" />
                            <asp:Button ID="btnExportarPDF" runat="server"
                                CssClass="btn btn-military-outline"
                                Text="Exportar a PDF"
                                OnClick="btnExportarPDF_Click" />
                            <asp:Button ID="btnImprimir" runat="server"
                                CssClass="btn btn-military-outline"
                                Text="Imprimir"
                                OnClick="btnImprimir_Click" />
                        </div>
                    </div>
                    <div class="col-md-4 text-end">
                        <small class="text-secondary">
                            <i class="fa-regular fa-clock"></i>
                            Última actualización: <asp:Label ID="lblUltimaActualizacion" runat="server" Text="---" />
                        </small>
                    </div>
                </div>
            </div>
        </div>

    </div>

    <!-- ===== SCRIPTS ===== -->
    <script type="text/javascript">
        // ===== INICIALIZAR GRÁFICOS =====
        var datosGraficos = <%= ObtenerDatosGraficos() %>;

        function initCharts() {
            try {
                var ctx1 = document.getElementById('chartAccesosDiarios');
                if (ctx1) {
                    new Chart(ctx1.getContext('2d'), {
                        type: 'bar',
                        data: {
                            labels: datosGraficos.labels || [],
                            datasets: [{
                                label: 'Accesos',
                                data: datosGraficos.values || [],
                                backgroundColor: 'rgba(0, 255, 200, 0.6)',
                                borderColor: '#00ffc8',
                                borderWidth: 2,
                                borderRadius: 5
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: true,
                            plugins: {
                                legend: {
                                    labels: {
                                        color: 'rgba(255,255,255,0.7)',
                                        font: { family: 'Poppins', size: 12 }
                                    }
                                }
                            },
                            scales: {
                                x: {
                                    grid: { color: 'rgba(255,255,255,0.05)' },
                                    ticks: { color: 'rgba(255,255,255,0.5)' }
                                },
                                y: {
                                    grid: { color: 'rgba(255,255,255,0.05)' },
                                    ticks: { color: 'rgba(255,255,255,0.5)', stepSize: 1 }
                                }
                            }
                        }
                    });
                    console.log('✅ Gráfico de barras creado');
                }

                var ctx2 = document.getElementById('chartDistribucion');
                if (ctx2) {
                    new Chart(ctx2.getContext('2d'), {
                        type: 'doughnut',
                        data: {
                            labels: ['Entradas', 'Salidas'],
                            datasets: [{
                                data: datosGraficos.entradas || [0, 0],
                                backgroundColor: ['rgba(0, 255, 200, 0.7)', 'rgba(255, 107, 107, 0.7)'],
                                borderColor: ['#00ffc8', '#ff6b6b'],
                                borderWidth: 2
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: true,
                            plugins: {
                                legend: {
                                    position: 'bottom',
                                    labels: {
                                        color: 'rgba(255,255,255,0.7)',
                                        font: { family: 'Poppins', size: 12 },
                                        padding: 20
                                    }
                                }
                            }
                        }
                    });
                    console.log('✅ Gráfico de dona creado');
                }
            } catch (error) {
                console.error('❌ Error al crear gráficos:', error);
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            console.log('📊 Inicializando gráficos...');
            setTimeout(initCharts, 500);
        });
    </script>

</asp:Content>