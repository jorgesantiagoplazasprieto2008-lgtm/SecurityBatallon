<%@ Page Title="Listado de Personal" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ListadoPersonal.aspx.cs" Inherits="ProyectoIndividual.Vista.Pages.ListadoPersonal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Listados.css" rel="stylesheet" />
    <link href="../Statics/CSS/ListadoPersonal.css" rel="stylesheet" />
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container listado-container">

        <div class="access-card">

            <!-- ===== ENCABEZADO ===== -->
            <div class="access-header">
                <div>
                    <h4>
                        <i class="bi bi-people-fill"></i>
                        LISTADO DE PERSONAL
                    </h4>
                    <small>Administración y gestión del personal registrado</small>
                </div>
                <span class="header-badge">
                    <i class="bi bi-person-fill"></i>
                    <asp:Label ID="lblTotalPersonal" runat="server" Text="0" /> registros
                </span>
            </div>

            <div class="card-body p-4">

                <!-- ===== FILTROS ===== -->
                <div class="filtros-panel">
                    <div class="row align-items-center g-3">
                        <div class="col-md-6">
                            <asp:TextBox ID="txtBuscar" runat="server"
                                CssClass="form-control form-control-military"
                                placeholder="Buscar por nombre, apellido, documento o correo..."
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
                <asp:ListView ID="lvPersonal" runat="server"
                    OnItemCommand="lvPersonal_ItemCommand"
                    OnPagePropertiesChanging="lvPersonal_PagePropertiesChanging">

                    <LayoutTemplate>
                        <div class="row g-4">
                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                        </div>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <div class="col-lg-4 col-md-6 fade-in" style="animation-delay: <%# (Container.DataItemIndex * 0.05) %>s;">
                            <div class='personal-card card-<%# Convert.ToBoolean(Eval("Activo")) ? "activo" : "inactivo" %>'>

                                <!-- FOTO -->
                                <div class="photo-container">
                                    <img src='<%# ResolveUrl("~/imagenes/") + (Eval("Foto") != null && !string.IsNullOrWhiteSpace(Eval("Foto").ToString()) ? Eval("Foto") : "default.png") %>?v=<%# DateTime.Now.Ticks %>'  
                                        alt="Foto de <%# Eval("Nombres") %>"
                                        onerror="this.src='<%# ResolveUrl("~/imagenes/default.png") %>'" />
                                    <div class='status-dot <%# Convert.ToBoolean(Eval("Activo")) ? "activo" : "inactivo" %>'></div>
                                </div>

                                <!-- ESTADO -->
                                <div>
                                    <span class='status-badge <%# Convert.ToBoolean(Eval("Activo")) ? "activo" : "inactivo" %>'>
                                        <i class='bi bi-<%# Convert.ToBoolean(Eval("Activo")) ? "check-circle" : "x-circle" %>'></i>
                                        <%# Convert.ToBoolean(Eval("Activo")) ? "ACTIVO" : "INACTIVO" %>
                                    </span>
                                </div>

                                <!-- NOMBRE -->
                                <h5 class="nombre-personal">
                                    <%# Eval("Nombres") %> <%# Eval("Apellidos") %>
                                </h5>

                                <div class="info-personal">
                                    <i class="bi bi-person-badge"></i>
                                    <%# Eval("CedulaCivil") %>
                                </div>

                                <!-- DETALLES -->
                                <div class="info-detalles">
                                    <p>
                                        <strong><i class="bi bi-card-text"></i> Cédula Militar:</strong>
                                        <%# Eval("CedulaMilitar") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-phone"></i> Teléfono:</strong>
                                        <%# Eval("Telefono") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-building"></i> Unidad:</strong>
                                        <%# Eval("UnidadNombre") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-tag"></i> Tipo:</strong>
                                        <%# Eval("TipoPersonalNombre") ?? "N/A" %>
                                    </p>
                                    <p>
                                        <strong><i class="bi bi-star"></i> Rango:</strong>
                                        <%# Eval("RangoNombre") ?? "N/A" %>
                                    </p>
                                </div>

                                <!-- BOTONES -->
                                <div class="acciones">
                                    <asp:LinkButton ID="btnEditar" runat="server"
                                        CommandName="Editar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-editar"
                                        ToolTip="Editar personal">
                                        <i class="bi bi-pencil-square"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnRemoverFoto" runat="server"
                                        CommandName="RemoverFoto"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-desactivar"
                                        Style="color: #ffd700; border-color: rgba(255, 215, 0, 0.3);"
                                        ToolTip="Remover fotografía y biometría"
                                        OnClientClick="return confirm('¿Está seguro de que desea remover la fotografía de este personal? Se restablecerá la imagen predeterminada.');"
                                        Visible='<%# Eval("Foto") != null && !Eval("Foto").ToString().Equals("default.png", StringComparison.OrdinalIgnoreCase) && !Eval("Foto").ToString().Equals("sinfoto.png", StringComparison.OrdinalIgnoreCase) %>'>
                                        <i class="bi bi-image-fill"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDesactivar" runat="server"
                                        CommandName="Desactivar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-desactivar"
                                        ToolTip="Desactivar personal"
                                        Visible='<%# Convert.ToBoolean(Eval("Activo")) %>'>
                                        <i class="bi bi-person-x-fill"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnActivar" runat="server"
                                        CommandName="Reactivar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn-accion btn-activar"
                                        ToolTip="Reactivar personal"
                                        Visible='<%# !Convert.ToBoolean(Eval("Activo")) %>'>
                                        <i class="bi bi-person-check-fill"></i>
                                    </asp:LinkButton>
                                </div>

                            </div>
                        </div>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <div class="empty-state">
                            <i class="bi bi-people"></i>
                            <h5>No hay personal registrado</h5>
                            <p class="text-muted">No se encontraron registros que coincidan con los criterios de búsqueda.</p>
                            <asp:Button ID="btnVolver" runat="server"
                                Text="Ver todos"
                                CssClass="btn btn-military"
                                OnClick="btnTodos_Click" />
                        </div>
                    </EmptyDataTemplate>

                </asp:ListView>

                <!-- ===== PAGINACIÓN ===== -->
                <div class="pagination-container">
                    <asp:DataPager ID="dpPersonal" runat="server"
                        PagedControlID="lvPersonal"
                        PageSize="9"
                        OnPreRender="dpPersonal_PreRender">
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