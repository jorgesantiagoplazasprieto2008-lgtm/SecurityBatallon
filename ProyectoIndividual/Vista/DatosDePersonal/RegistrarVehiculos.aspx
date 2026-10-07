<%@ Page Title="Registro de Vehículos" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="RegistrarVehiculos.aspx.cs" Inherits="ProyectoIndividual.Vista.Pages.RegistrarVehiculos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Registros.css" rel="stylesheet" />
    <link href="../Statics/CSS/RegistroVehiculo.css" rel="stylesheet" />
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container registro-container">

        <div class="access-card">

            <!-- ===== ENCABEZADO ===== -->
            <div class="access-header">
                <div style="display: flex; align-items: center; gap: 15px;">
                    <div class="vehicle-icon">
                        <i class="bi bi-truck"></i>
                    </div>
                    <div>
                        <h4>
                            <i class="bi bi-car-front-fill me-2"></i>
                            <asp:Literal ID="litTitulo" runat="server" Text="Registro de Vehículo" />
                        </h4>
                        <small>Gestión y administración de vehículos institucionales</small>
                    </div>
                </div>
                <span class="header-badge" id="badgeEstado">
                    <i class="bi bi-plus-circle"></i>
                    Nuevo registro
                </span>
            </div>

            <div class="card-body p-4">

                <!-- ===== DATOS DEL VEHÍCULO ===== -->
                <div class="vehicle-panel">
                    <h5 class="section-title">
                        <i class="bi bi-truck-front-fill"></i>
                        Datos del Vehículo
                    </h5>

                    <div class="row g-3">

                        <div class="col-md-6">
                            <label class="form-label">
                                <i class="bi bi-card-heading"></i> Placa
                                <span class="text-danger">*</span>
                            </label>
                            <asp:TextBox ID="txtPlaca" runat="server"
                                CssClass="form-control"
                                MaxLength="20"
                                placeholder="Ej: ABC-123"
                                autocomplete="off" />
                            <small class="info-text">
                                <i class="bi bi-info-circle"></i>
                                Ingrese la placa del vehículo sin espacios
                            </small>
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                <i class="bi bi-tag"></i> Marca
                                <span class="text-danger">*</span>
                            </label>
                            <asp:TextBox ID="txtMarca" runat="server"
                                CssClass="form-control"
                                MaxLength="100"
                                placeholder="Ej: Toyota"
                                autocomplete="off" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                <i class="bi bi-calendar3"></i> Modelo
                                <span class="text-danger">*</span>
                            </label>
                            <asp:TextBox ID="txtModelo" runat="server"
                                CssClass="form-control"
                                MaxLength="100"
                                placeholder="Ej: Hilux 2024"
                                autocomplete="off" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">
                                <i class="bi bi-palette"></i> Color
                                <span class="text-danger">*</span>
                            </label>
                            <asp:TextBox ID="txtColor" runat="server"
                                CssClass="form-control"
                                MaxLength="50"
                                placeholder="Ej: Verde Militar"
                                autocomplete="off" />
                        </div>

                        <div class="col-md-4">
                            <label class="form-label">
                                <i class="bi bi-people"></i> Capacidad de Pasajeros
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

                        <div class="col-md-8">
                            <label class="form-label">
                                <i class="bi bi-truck"></i> Tipo de Vehículo
                                <span class="text-danger">*</span>
                            </label>
                            <asp:DropDownList ID="ddlTipoVehiculo" runat="server"
                                CssClass="form-select">
                            </asp:DropDownList>
                        </div>

                    </div>
                </div>

                <!-- ===== ASIGNACIÓN DE CONDUCTOR ===== -->
                <div class="vehicle-panel">
                    <h5 class="section-title">
                        <i class="bi bi-person-badge-fill"></i>
                        Asignación de Conductor
                    </h5>

                    <div class="row">
                        <div class="col-md-8">
                            <label class="form-label">
                                <i class="bi bi-person"></i> Conductor Responsable
                            </label>
                            <asp:DropDownList ID="ddlConductor" runat="server"
                                CssClass="form-select">
                            </asp:DropDownList>
                            <small class="info-text">
                                <i class="bi bi-info-circle"></i>
                                La asignación es opcional y podrá realizarse posteriormente
                            </small>
                        </div>
                    </div>
                </div>

                <!-- ===== BOTONES DE ACCIÓN ===== -->
                <div class="mt-4 d-flex gap-3 flex-wrap">
                    <asp:Button ID="btnGuardar" runat="server"
                        Text="GUARDAR VEHÍCULO"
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
        // ===== VALIDACIÓN DE NÚMERO DE PASAJEROS =====
        document.addEventListener('DOMContentLoaded', function () {
            let pasajeros = document.getElementById('<%= txtPasajeros.ClientID %>');
            if (pasajeros) {
                // Evitar valores negativos
                pasajeros.addEventListener('input', function () {
                    if (this.value < 0 || this.value === '') {
                        this.value = 0;
                    }
                });

                // Solo números
                pasajeros.addEventListener('keypress', function (e) {
                    if (e.key < '0' || e.key > '9') {
                        e.preventDefault();
                    }
                });
            }

            // ===== DETECTAR MODO EDICIÓN =====
            let urlParams = new URLSearchParams(window.location.search);
            let id = urlParams.get('id');
            let badge = document.getElementById('badgeEstado');
            let titulo = document.getElementById('<%= litTitulo.ClientID %>');

            if (id && parseInt(id) > 0) {
                if (badge) {
                    badge.innerHTML = '<i class="bi bi-pencil-square"></i> Editando';
                    badge.className = 'header-badge';
                    badge.style.borderColor = 'rgba(212, 175, 55, 0.3)';
                    badge.style.color = '#d4af37';
                    badge.style.background = 'rgba(212, 175, 55, 0.1)';
                }
            }
        });

        // ===== CONVERTIR PLACA A MAYÚSCULAS AUTOMÁTICAMENTE =====
        document.addEventListener('DOMContentLoaded', function () {
            let placa = document.getElementById('<%= txtPlaca.ClientID %>');
            if (placa) {
                placa.addEventListener('input', function () {
                    this.value = this.value.toUpperCase();
                });
            }
        });

        console.log('🚗 Registro de Vehículos - Batallón de Drones');
    </script>

</asp:Content>