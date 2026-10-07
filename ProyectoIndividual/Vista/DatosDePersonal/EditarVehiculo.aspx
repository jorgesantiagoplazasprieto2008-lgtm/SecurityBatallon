<%@ Page Title="Editar Vehículo" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="EditarVehiculo.aspx.cs" Inherits="ProyectoIndividual.Vista.Pages.EditarVehiculo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Registros.css" rel="stylesheet" />   
    <link href="../Statics/CSS/EditarVehiculo.css" rel="stylesheet" />   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container edit-container">

        <div class="access-card">

            <!-- ===== ENCABEZADO ===== -->
            <div class="access-header">
                <div style="display: flex; align-items: center; gap: 15px;">
                    <div class="vehicle-icon">
                        <i class="bi bi-truck"></i>
                    </div>
                    <div>
                        <h4>
                            <i class="bi bi-pencil-square"></i>
                            EDITAR VEHÍCULO
                        </h4>
                        <small>Actualización de datos del vehículo institucional</small>
                    </div>
                </div>
                <span class="header-badge">
                    <i class="bi bi-car-front-fill"></i>
                    ID:
                    <asp:Literal ID="litIdVehiculo" runat="server" Text="---" />
                </span>
            </div>

            <div class="card-body p-4">

                <!-- ===== INFORMACIÓN DEL REGISTRO (SOLO LECTURA) ===== -->
                <div class="section-title">
                    <i class="bi bi-info-circle"></i>
                    Información del Registro
                    <span class="badge-info">No editable</span>
                </div>

                <div class="row g-3 mb-4">

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-card-heading"></i>Número de VIN
                        </label>
                        <asp:TextBox ID="txtVIN" runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-card-text"></i>Placa
                        </label>
                        <asp:TextBox ID="txtPlaca" runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                </div>

                <!-- ===== DATOS EDITABLES ===== -->
                <div class="section-title">
                    <i class="bi bi-pencil"></i>
                    Datos Editables
    <span class="badge-info">Campos con * son obligatorios</span>
                </div>

                <div class="row g-3">

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-tag"></i>Marca
            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtMarca" runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Ej: Toyota" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-calendar3"></i>Modelo
            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtModelo" runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Ej: Hilux 2024" />
                    </div>

                    <!-- ===== NUEVO CAMPO COLOR ===== -->
                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-palette"></i>Color
            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtColor" runat="server"
                            CssClass="form-control"
                            MaxLength="50"
                            placeholder="Ej: Verde Militar" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-people"></i>Número de Pasajeros
            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtPasajeros" runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            placeholder="0"
                            min="0" />
                        <small class="info-text">
                            <i class="bi bi-info-circle"></i>
                            Mínimo 0 pasajeros
                        </small>
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-truck"></i>Tipo de Vehículo
            <span class="text-danger">*</span>
                        </label>
                        <asp:DropDownList ID="ddlTipoVehiculo" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                </div>
                <!-- ===== ASIGNACIÓN DE CONDUCTOR ===== -->
                <div class="section-title mt-4">
                    <i class="bi bi-person-badge-fill"></i>
                    Conductor Asignado
                </div>

                <div class="row">
                    <div class="col-md-8">
                        <label class="form-label">
                            <i class="bi bi-person"></i>Conductor Responsable
                        </label>
                        <asp:DropDownList ID="ddlConductor" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                        <small class="info-text">
                            <i class="bi bi-info-circle"></i>
                            Selecciona "Sin asignar" para retirar el conductor actual
                        </small>
                    </div>
                </div>

                <!-- ===== BOTONES DE ACCIÓN ===== -->
                <div class="mt-4 d-flex gap-3 flex-wrap">
                    <asp:Button ID="btnGuardar" runat="server"
                        Text="Guardar Cambios"
                        CssClass="btn btn-military"
                        OnClick="btnGuardar_Click" />

                    <asp:HyperLink ID="hlVolver" runat="server"
                        NavigateUrl="~/Vista/DatosDePersonal/ListadoVehiculos.aspx"
                        CssClass="btn-back">
                        <i class="bi bi-arrow-left-circle me-2"></i>
                        Volver al listado
                    </asp:HyperLink>
                </div>

            </div>

        </div>

    </div>

    <!-- ===== SCRIPTS ===== -->
    <script type="text/javascript">
        // ===== ACTUALIZAR FECHA EN EL HEADER =====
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
            const badges = document.querySelectorAll('.header-badge');
            badges.forEach(badge => {
                if (!badge.textContent.includes('ID:')) {
                    badge.innerHTML = `<i class="bi bi-clock me-1"></i> ${fechaHora}`;
                }
            });
        }

        document.addEventListener('DOMContentLoaded', function () {
            actualizarFechaHora();
            setInterval(actualizarFechaHora, 1000);

            // ===== MOSTRAR ID DEL VEHÍCULO =====
            const urlParams = new URLSearchParams(window.location.search);
            const id = urlParams.get('id');
            if (id) {
                const litId = document.getElementById('<%= litIdVehiculo.ClientID %>');
                if (litId) {
                    litId.textContent = id;
                }
            }

            // ===== VALIDACIÓN DE NÚMERO DE PASAJEROS =====
            let pasajeros = document.getElementById('<%= txtPasajeros.ClientID %>');
            if (pasajeros) {
                pasajeros.addEventListener('input', function () {
                    if (this.value < 0 || this.value === '') {
                        this.value = 0;
                    }
                });

                pasajeros.addEventListener('keypress', function (e) {
                    if (e.key < '0' || e.key > '9') {
                        e.preventDefault();
                    }
                });
            }
        });

        console.log('🚗 Editar Vehículo - Batallón de Drones');
    </script>

</asp:Content>
