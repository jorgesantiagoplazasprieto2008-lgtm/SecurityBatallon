<%@ Page Title="Control de Acceso Vehicular" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ControlAccesoVehicular.aspx.cs" Inherits="ProyectoIndividual.Vista.Monitoreo.ControlAccesoVehicular" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
    <link href="../Statics/CSS/ControlAcceso.css" rel="stylesheet" />
    <style>
        .badge-dentro {
            background-color: rgba(40, 167, 69, 0.2);
            color: #28a745;
            border: 1px solid #28a745;
            padding: 5px 12px;
            border-radius: 12px;
            font-weight: 600;
        }
        .badge-fuera {
            background-color: rgba(220, 53, 69, 0.2);
            color: #dc3545;
            border: 1px solid #dc3545;
            padding: 5px 12px;
            border-radius: 12px;
            font-weight: 600;
        }
        .badge-inactivo {
            background-color: rgba(220, 53, 69, 0.35);
            color: #ff5252;
            border: 1px solid #ff5252;
            padding: 5px 14px;
            border-radius: 12px;
            font-weight: 700;
            letter-spacing: 0.5px;
            box-shadow: 0 0 10px rgba(255, 82, 82, 0.3);
        }
        .badge-disponible {
            background-color: rgba(40, 167, 69, 0.25);
            color: #28a745;
            border: 1px solid #28a745;
            padding: 5px 14px;
            border-radius: 12px;
            font-weight: 600;
        }
        .placa-badge {
            font-family: 'Courier New', Courier, monospace;
            font-size: 1.8rem;
            font-weight: bold;
            letter-spacing: 3px;
            background: #111;
            color: #ffd700;
            padding: 8px 18px;
            border-radius: 8px;
            border: 2px solid #ffd700;
            display: inline-block;
            box-shadow: 0 0 10px rgba(255, 215, 0, 0.3);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="container access-container">
        <div class="row justify-content-center">
            <div class="col-lg-12">

                <div class="access-card">

                    <!-- ENCABEZADO -->
                    <div class="access-header">
                        <h4>
                            <i class="fa-solid fa-car-shield"></i>
                            MONITOREO Y CONTROL DE ACCESO VEHICULAR
                        </h4>
                        <span class="header-badge">
                            <i class="fa-solid fa-gate me-1"></i>
                            GARITA VEHICULAR PRINCIPAL
                        </span>
                    </div>

                    <div class="card-body p-4">

                        <asp:UpdatePanel ID="UpdatePanelVehicular" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>

                                <!-- MENSAJES DE ALERTA -->
                                <asp:Panel ID="pnlAlerta" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
                                    <asp:Label ID="lblMensajeAlerta" runat="server" />
                                </asp:Panel>

                                <!-- PANEL 1: BÚSQUEDA DE VEHÍCULO POR PLACA -->
                                <div class="panel-military">
                                    <div class="panel-header">
                                        <h5><i class="fa-solid fa-search"></i>BÚSQUEDA Y VERIFICACIÓN DE VEHÍCULO</h5>
                                        <span class="panel-status active">
                                            <i class="fa-solid fa-shield"></i>Garita Activa
                                        </span>
                                    </div>
                                    <div class="panel-body">
                                        <div class="row align-items-end">
                                            <div class="col-md-8 mb-3">
                                                <label class="form-label-military" for="<%= txtPlacaBuscar.ClientID %>">
                                                    <i class="fa-solid fa-rectangle-ad me-1"></i>Placa o Matrícula Vehicular:
                                                </label>
                                                <asp:TextBox ID="txtPlacaBuscar" runat="server"
                                                    CssClass="form-control form-control-military text-uppercase"
                                                    placeholder="Ej: ABC-1234 o M-9876" MaxLength="15" />
                                            </div>
                                            <div class="col-md-4 mb-3">
                                                <asp:Button ID="btnBuscarPlaca" runat="server"
                                                    CssClass="btn btn-military-primary w-100"
                                                    Text="Buscar Vehículo"
                                                    OnClick="btnBuscarPlaca_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- PANEL 2: DETALLES DEL VEHÍCULO Y ESTADO ACTUAL -->
                                <asp:Panel ID="pnlDetalleVehiculo" runat="server" Visible="false">
                                    <div class="panel-military">
                                        <div class="panel-header">
                                            <h5><i class="fa-solid fa-car"></i>DATOS DEL VEHÍCULO REGISTRADO</h5>
                                            <span class="panel-status">
                                                Estado: <asp:Label ID="lblEstadoActualBadge" runat="server" Text="---" />
                                            </span>
                                        </div>
                                        <div class="panel-body">
                                            <div class="row align-items-center">
                                                <div class="col-md-4 text-center mb-3">
                                                    <div class="mb-2">
                                                        <asp:Label ID="lblPlacaDisplay" runat="server" CssClass="placa-badge" Text="AAA-000" />
                                                    </div>
                                                    <small class="text-muted d-block">Matrícula Registrada</small>
                                                </div>

                                                <div class="col-md-8">
                                                    <div class="row">
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-industry me-1"></i>Marca:</div>
                                                            <div class="info-value"><asp:Label ID="lblMarca" runat="server" Text="---" /></div>
                                                        </div>
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-car-side me-1"></i>Modelo:</div>
                                                            <div class="info-value"><asp:Label ID="lblModelo" runat="server" Text="---" /></div>
                                                        </div>
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-palette me-1"></i>Color:</div>
                                                            <div class="info-value"><asp:Label ID="lblColor" runat="server" Text="---" /></div>
                                                        </div>
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-truck-monster me-1"></i>Tipo de Vehículo:</div>
                                                            <div class="info-value"><asp:Label ID="lblTipoVehiculo" runat="server" Text="---" /></div>
                                                        </div>
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-user-tie me-1"></i>Conductor Habitual:</div>
                                                            <div class="info-value"><asp:Label ID="lblConductorHabitual" runat="server" Text="---" /></div>
                                                        </div>
                                                        <div class="col-md-6 mb-2">
                                                            <div class="info-label"><i class="fa-solid fa-shield-halved me-1"></i>Disponibilidad Operativa:</div>
                                                            <div class="info-value"><asp:Label ID="lblDisponibilidad" runat="server" Text="---" /></div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <hr style="border-color: rgba(255,255,255,0.1);" />

                                            <!-- SECCIÓN CONDUCTOR ACTUAL Y OCUPANTES -->
                                            <div class="row mt-3">
                                                <div class="col-md-6 mb-3">
                                                    <label class="form-label-military">
                                                        <i class="fa-solid fa-id-card me-1"></i>Cédula Conductor Actual (Opcional):
                                                    </label>
                                                    <div class="input-group">
                                                        <asp:TextBox ID="txtCedulaConductor" runat="server" CssClass="form-control form-control-military" placeholder="Cédula del conductor al volante" />
                                                        <asp:Button ID="btnValidarConductor" runat="server" CssClass="btn btn-outline-info" Text="Verificar" OnClick="btnValidarConductor_Click" />
                                                    </div>
                                                    <asp:Label ID="lblNombreConductorActual" runat="server" CssClass="small text-info mt-1 d-block" />
                                                </div>

                                                <div class="col-md-3 mb-3">
                                                    <label class="form-label-military">
                                                        <i class="fa-solid fa-users me-1"></i>Nº Pasajeros:
                                                    </label>
                                                    <asp:TextBox ID="txtNumeroPasajeros" runat="server" TextMode="Number" CssClass="form-control form-control-military" Text="1" min="1" max="50" />
                                                </div>

                                                <div class="col-md-3 mb-3">
                                                    <label class="form-label-military">
                                                        <i class="fa-solid fa-torii-gate me-1"></i>Punto de Control:
                                                    </label>
                                                    <asp:DropDownList ID="ddlPuntoControl" runat="server" CssClass="form-select form-control-military">
                                                        <asp:ListItem Value="1" Text="Garita Principal Vehicular" />
                                                        <asp:ListItem Value="2" Text="Garita Secundaria / Carga" />
                                                        <asp:ListItem Value="3" Text="Puesto de Control Interno" />
                                                    </asp:DropDownList>
                                                </div>

                                                <div class="col-md-12 mb-3">
                                                    <label class="form-label-military">
                                                        <i class="fa-solid fa-clipboard-list me-1"></i>Observaciones / Inspección de Guardia:
                                                    </label>
                                                    <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control form-control-military" placeholder="Novedades en inspección de baúl, autorización especial, etc." />
                                                </div>
                                            </div>

                                            <!-- ACCIONES DE INGRESO / SALIDA -->
                                            <div class="row mt-2">
                                                <div class="col-md-6 mb-2">
                                                    <asp:Button ID="btnRegistrarEntrada" runat="server"
                                                        CssClass="btn btn-success w-100 py-3 fw-bold"
                                                        Text="⬇️ REGISTRAR ENTRADA VEHICULAR"
                                                        OnClick="btnRegistrarEntrada_Click" />
                                                </div>
                                                <div class="col-md-6 mb-2">
                                                    <asp:Button ID="btnRegistrarSalida" runat="server"
                                                        CssClass="btn btn-danger w-100 py-3 fw-bold"
                                                        Text="⬆️ REGISTRAR SALIDA VEHICULAR"
                                                        OnClick="btnRegistrarSalida_Click" />
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </asp:Panel>

                                <!-- PANEL 3: HISTORIAL DE ÚLTIMOS MOVIMIENTOS EN GARITA -->
                                <div class="panel-military mt-4">
                                    <div class="panel-header">
                                        <h5><i class="fa-solid fa-clock-rotate-left"></i>ÚLTIMOS MOVIMIENTOS VEHICULARES EN GARITA</h5>
                                    </div>
                                    <div class="panel-body">
                                        <div class="table-responsive">
                                            <asp:GridView ID="gvUltimosMovimientos" runat="server" AutoGenerateColumns="false"
                                                CssClass="table table-dark table-hover table-striped align-middle mb-0"
                                                EmptyDataText="No se registran movimientos vehiculares recientes.">
                                                <Columns>
                                                    <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                                                    <asp:TemplateField HeaderText="Placa">
                                                        <ItemTemplate>
                                                            <span class="badge bg-warning text-dark font-monospace fs-6"><%# Eval("Vehiculo.Placa") %></span>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Vehículo">
                                                        <ItemTemplate>
                                                            <%# Eval("Vehiculo.Marca") %> <%# Eval("Vehiculo.Modelo") %> (<%# Eval("Vehiculo.Color") %>)
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Movimiento">
                                                        <ItemTemplate>
                                                            <span class='<%# Eval("TipoMovimiento").ToString() == "ENTRADA" ? "badge bg-success" : "badge bg-danger" %>'>
                                                                <%# Eval("TipoMovimiento") %>
                                                            </span>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Pasajeros">
                                                        <ItemTemplate>
                                                            <i class="fa-solid fa-users me-1"></i><%# Eval("NumeroPasajeros") %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" NullDisplayText="Sin novedades" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>
