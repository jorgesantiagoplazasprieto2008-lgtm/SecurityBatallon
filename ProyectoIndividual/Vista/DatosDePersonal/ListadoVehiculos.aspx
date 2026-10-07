<%@ Page Title="Listado de Vehículos" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ListadoVehiculos.aspx.cs" Inherits="ProyectoIndividual.Vista.Pages.ListadoVehiculos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Listados.css" rel="stylesheet" />   
    <link href="../Statics/CSS/ListadoVehiculo.css" rel="stylesheet" />   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container listado-container">

        <div class="access-card">

            <!-- ===== ENCABEZADO ===== -->
            <div class="access-header">
                <div>
                    <h4>
                        <i class="bi bi-truck-front-fill"></i>
                        LISTADO DE VEHÍCULOS
                    </h4>
                    <small>Administración y control de vehículos registrados</small>
                </div>
                <span class="header-badge">
                    <i class="bi bi-truck"></i>
                    <asp:Label ID="lblTotalVehiculos" runat="server" Text="0" /> registros
                </span>
            </div>

            <div class="card-body p-4">

                <!-- ===== FILTROS ===== -->
                <div class="filtros-panel">
                    <div class="row align-items-center g-3">
                        <div class="col-md-6">
                            <asp:TextBox ID="txtBuscar" runat="server"
                                CssClass="form-control form-control-military"
                                placeholder="Buscar por placa, marca, modelo o conductor..."
                                autocomplete="off" />
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnBuscar" runat="server"
                                Text="Buscar"
                                CssClass="btn btn-military w-100"
                                OnClick="btnBuscar_Click" />
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnTodos" runat="server"
                                Text="Mostrar Todos"
                                CssClass="btn btn-military-outline w-100"
                                OnClick="btnTodos_Click" />
                        </div>
                    </div>
                </div>

                <!-- ===== LISTVIEW ===== -->
                <asp:ListView ID="lvVehiculos" runat="server"
                    OnItemCommand="lvVehiculos_ItemCommand"
                    OnPagePropertiesChanging="lvVehiculos_PagePropertiesChanging">

                    <LayoutTemplate>
                        <div class="row g-4">
                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                        </div>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <div class="col-lg-4 col-md-6 fade-in" style="animation-delay: <%# (Container.DataItemIndex * 0.05) %>s;">
                            <div class='vehicle-card card-<%# Convert.ToBoolean(Eval("Activo")) ? "activo" : "inactivo" %>'>

                                <!-- ENCABEZADO -->
                                <div class="d-flex align-items-center gap-3">
                                    <div class='vehicle-icon <%# Convert.ToBoolean(Eval("Activo")) ? "" : "inactivo" %>'>
                                        <i class="bi bi-car-front-fill"></i>
                                    </div>
                                    <div class="vehicle-info">
                                        <div class="d-flex align-items-center">
                                            <h5><%# Eval("Placa") %></h5>
                                            <span class='status-badge <%# Convert.ToBoolean(Eval("Activo")) ? "activo" : "inactivo" %>'>
                                                <i class='bi bi-<%# Convert.ToBoolean(Eval("Activo")) ? "check-circle" : "x-circle" %>'></i>
                                                <%# Convert.ToBoolean(Eval("Activo")) ? "ACTIVO" : "INACTIVO" %>
                                            </span>
                                        </div>
                                        <div class="subtitle">
                                            <i class="bi bi-tag"></i>
                                            <%# Eval("Marca") %> - <%# Eval("Modelo") %>
                                        </div>
                                    </div>
                                </div>

                                <!-- DETALLES -->
                                <div class="info-detalles">
                                    <p>
                                        <strong><i class="bi bi-palette"></i> Color:</strong>
                                        <%# Eval("Color") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-truck"></i> Tipo:</strong>
                                        <%# Eval("tipoVehiculoNombre") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-people"></i> Capacidad:</strong>
                                        <%# Eval("NumeroPasajeros") ?? "0" %> pasajeros
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-person"></i> Conductor:</strong>
                                        <%# string.IsNullOrEmpty(Eval("Conductor")?.ToString()) 
                                            ? "<span class='badge-sin-conductor'>Sin asignar</span>" 
                                            : $"<span class='badge-conductor'>{Eval("Conductor")}</span>" %>
                                    </p>
                                </div>

                                <!-- BOTONES -->
                                <div class="acciones">
                                    <asp:LinkButton ID="btnEditar" runat="server"
                                        CommandName="Editar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-editar"
                                        ToolTip="Editar vehículo">
                                        <i class="bi bi-pencil-square"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDesactivar" runat="server"
                                        CommandName="Desactivar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-desactivar"
                                        ToolTip="Desactivar vehículo"
                                        Visible='<%# Convert.ToBoolean(Eval("Activo")) %>'>
                                        <i class="bi bi-x-circle"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnActivar" runat="server"
                                        CommandName="Reactivar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-activar"
                                        ToolTip="Reactivar vehículo"
                                        Visible='<%# !Convert.ToBoolean(Eval("Activo")) %>'>
                                        <i class="bi bi-check-circle"></i>
                                    </asp:LinkButton>
                                </div>

                            </div>
                        </div>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="bi bi-truck"></i>
                            <h5>No hay vehículos registrados</h5>
                            <p class="text-muted">No se encontraron vehículos que coincidan con los criterios de búsqueda.</p>
                            <asp:Button ID="btnVolver" runat="server"
                                Text="Ver todos"
                                CssClass="btn btn-military"
                                OnClick="btnTodos_Click" />
                        </div>
                    </EmptyDataTemplate>

                </asp:ListView>

                <!-- ===== PAGINACIÓN ===== -->
                <div class="pagination-container">
                    <asp:DataPager ID="dpVehiculos" runat="server"
                        PagedControlID="lvVehiculos"
                        PageSize="9"
                        OnPreRender="dpVehiculos_PreRender">
                        <Fields>
                            <asp:NextPreviousPagerField
                                ButtonCssClass="btn btn-military-outline"
                                PreviousPageText="‹ Anterior"
                                NextPageText="Siguiente ›"
                                ShowFirstPageButton="true"
                                ShowLastPageButton="true"
                                FirstPageText="« Primero"
                                LastPageText="Último »"
                                ButtonType="Button" />
                            <asp:NumericPagerField
                                ButtonCount="5"
                                CurrentPageLabelCssClass="btn btn-military"
                                NumericButtonCssClass="btn btn-military-outline"
                                ButtonType="Button" />
                        </Fields>
                    </asp:DataPager>
                </div>

            </div>
        </div>
    </div>

</asp:Content>