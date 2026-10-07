<%@ Page Title="Editar Personal" Language="C#" MasterPageFile="~/Vista/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="EditarPersonal.aspx.cs" Inherits="ProyectoIndividual.Vista.Pages.EditarPersonal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Statics/CSS/Registros.css" rel="stylesheet" />
    <link href="../Statics/CSS/EditarPersonal.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container edit-container">

        <div class="access-card">

            <!-- ===== ENCABEZADO ===== -->
            <div class="access-header">
                <div>
                    <h4>
                        <i class="bi bi-pencil-square"></i>
                        EDITAR PERSONAL
                    </h4>
                    <small>Actualización de datos del personal militar</small>
                </div>
                <span class="header-badge">
                    <i class="bi bi-person-fill"></i>
                    ID:
                    <asp:Literal ID="litIdPersonal" runat="server" Text="---" />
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
                            <i class="bi bi-card-heading"></i>Número de Documento
                        </label>
                        <asp:TextBox ID="txtDocumento" runat="server"
                            CssClass="form-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-id-card"></i>Cédula Militar
                        </label>
                        <asp:TextBox ID="txtCedulaMilitar" runat="server"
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
                            <i class="bi bi-person"></i>Nombres
                            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtNombres" runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Ingrese los nombres" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-person"></i>Apellidos
                            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtApellidos" runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Ingrese los apellidos" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-envelope"></i>Correo Electrónico
                            <span class="text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtCorreo" runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            TextMode="Email"
                            placeholder="usuario@ejercito.mil.co" />
                    </div>

                    <div class="col-md-6">
                        <label class="form-label">
                            <i class="bi bi-phone"></i>Teléfono
                        </label>
                        <asp:TextBox ID="txtTelefono" runat="server"
                            CssClass="form-control"
                            MaxLength="200"
                            placeholder="Ej: 3216549870" />
                    </div>

                    <div class="col-md-4">
                        <label class="form-label">
                            <i class="bi bi-building"></i>Unidad
                            <span class="text-danger">*</span>
                        </label>
                        <asp:DropDownList ID="ddlUnidad" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label">
                            <i class="bi bi-person-badge"></i>Tipo de Personal
                            <span class="text-danger">*</span>
                        </label>
                        <asp:DropDownList ID="ddlTipo" runat="server"
                            CssClass="form-select"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-4">
                        <label class="form-label">
                            <i class="bi bi-star"></i>Rango
                        </label>
                        <asp:DropDownList ID="ddlRango" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                        <small class="info-text">
                            <i class="bi bi-info-circle"></i>
                            Se actualiza según el tipo de personal seleccionado
                        </small>
                    </div>

                </div>

                <!-- ===== FOTO ===== -->
                <div class="section-title mt-4">
                    <i class="bi bi-camera"></i>
                    Fotografía
                </div>

                <div class="row align-items-center">

                    <div class="col-md-3 text-center">
                        <div class="photo-container">
                            <span class="photo-label">
                                <i class="bi bi-image"></i>Foto Actual
                            </span>
                            <asp:Image ID="imgPreview" runat="server"
                                CssClass="rounded"
                                ImageUrl="https://placehold.co/120x120/1a1a2e/00ffc8?text=Sin+Foto" />
                        </div>

                        <asp:Label ID="lblEstadoFoto" runat="server" CssClass="badge mt-2 d-block text-wrap" />

                        <asp:LinkButton ID="btnRemoverFoto" runat="server"
                            CssClass="btn btn-outline-danger btn-sm mt-2 w-100"
                            OnClick="btnRemoverFoto_Click"
                            OnClientClick="return confirm('¿Está seguro de que desea remover la fotografía de este personal? Esta acción restablecerá la imagen predeterminada y eliminará las capturas biométricas vinculadas a este registro.');">
                            <i class="bi bi-trash-fill me-1"></i>Remover Fotografía
                        </asp:LinkButton>
                    </div>

                    <div class="col-md-9">
                        <label class="form-label">
                            <i class="bi bi-upload"></i>Cambiar Fotografía
                        </label>
                        <div class="file-upload-wrapper">
                            <asp:FileUpload ID="fuFoto" runat="server"
                                CssClass="form-control"
                                ClientIDMode="Static"
                                onchange="previewImageEdit(this);"
                                Accept=".jpg,.jpeg,.png" />
                        </div>
                        <asp:HiddenField ID="hfFotoEditadaBase64" runat="server" ClientIDMode="Static" />
                        <small class="info-text d-block mb-2">
                            <i class="bi bi-info-circle"></i>
                            Opcional. Formatos permitidos: JPG, JPEG, PNG.
                            Para garantizar el reconocimiento facial, suba fotos con el <strong>rostro frontal bien visible, sin accesorios que obstruyan la cara y con buena iluminación</strong>.
                            Si no selecciona ninguna, se mantiene la imagen actual.
                        </small>

                        <div class="form-check mt-3 p-2 rounded" style="background: rgba(255, 107, 107, 0.08); border: 1px dashed rgba(255, 107, 107, 0.3);">
                            <asp:CheckBox ID="chkRemoverFoto" runat="server" CssClass="form-check-input ms-0 me-2" />
                            <label class="form-check-label text-warning small fw-semibold" for="<%= chkRemoverFoto.ClientID %>">
                                <i class="bi bi-exclamation-triangle-fill me-1"></i>Remover fotografía actual al guardar cambios (restablece a predeterminada y purga capturas biométricas)
                            </label>
                        </div>
                    </div>

                </div>

                <!-- ===== BOTONES DE ACCIÓN ===== -->
                <div class="mt-4 d-flex gap-3 flex-wrap">
                    <asp:Button ID="btnGuardar" runat="server"
                        Text="Guardar Cambios"
                        CssClass="btn btn-military"
                        OnClick="btnGuardar_Click" />

                    <asp:HyperLink ID="hlVolver" runat="server"
                        NavigateUrl="~/Vista/DatosDePersonal/ListadoPersonal.aspx"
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

            // ===== MOSTRAR ID DEL PERSONAL =====
            const urlParams = new URLSearchParams(window.location.search);
            const id = urlParams.get('id');
            if (id) {
                const litId = document.getElementById('<%= litIdPersonal.ClientID %>');
                if (litId) {
                    litId.textContent = id;
                }
            }
        });
        document.addEventListener('DOMContentLoaded', function () {
            // Obtener el ID del personal desde la URL
            const urlParams = new URLSearchParams(window.location.search);
            const id = urlParams.get('id');

            // Actualizar el título de la pestaña
            if (id) {
                document.title = `Editar Personal #${id} - Sistema Batallón`;
            }
        });    

        // ===== PREVISUALIZAR FOTOGRAFÍA AL SELECCIONAR ARCHIVO =====
        function previewImageEdit(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();
                reader.onload = function (e) {
                    let img = document.getElementById('<%= imgPreview.ClientID %>');
                    if (img) img.src = e.target.result;
                    let hf = document.getElementById('hfFotoEditadaBase64');
                    if (hf) hf.value = e.target.result;
                    let lbl = document.getElementById('<%= lblEstadoFoto.ClientID %>');
                    if (lbl) {
                        lbl.textContent = 'Nueva fotografía seleccionada (guardar para aplicar)';
                        lbl.className = 'badge bg-warning text-dark mt-2 d-block text-wrap';
                    }
                    let chk = document.getElementById('<%= chkRemoverFoto.ClientID %>');
                    if (chk) chk.checked = false;
                };
                reader.readAsDataURL(input.files[0]);
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            // Restaurar previsualización si ya se había seleccionado foto antes de un postback
            let hfFoto = document.getElementById('hfFotoEditadaBase64');
            let img = document.getElementById('<%= imgPreview.ClientID %>');
            if (hfFoto && hfFoto.value && hfFoto.value.startsWith('data:image')) {
                if (img) img.src = hfFoto.value;
            }
        });

        console.log('✏️ Editar Personal - Batallón de Drones');
    </script>

</asp:Content>
