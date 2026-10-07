using ProyectoIndividual.Datos;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoIndividual.Vista.Administracion
{
    public partial class GestionUsuarios : System.Web.UI.Page
    {
        private readonly UsuariosL usuariosL = new UsuariosL();
        private readonly RegistroSesionesD sesionesD = new RegistroSesionesD();

        public string TabActivo => string.IsNullOrEmpty(hfTabActivo.Value) ? "usuarios" : hfTabActivo.Value;

        private int IdUsuarioAuditor
        {
            get
            {
                if (Session["IdUsuario"] != null && int.TryParse(Session["IdUsuario"].ToString(), out int idSesion))
                    return idSesion;

                string email = Session["Email"]?.ToString() ?? Session["Usuario"]?.ToString();
                if (!string.IsNullOrEmpty(email))
                {
                    int idDb = sesionesD.ObtenerIdUsuarioPorEmail(email);
                    if (idDb > 0)
                    {
                        Session["IdUsuario"] = idDb;
                        return idDb;
                    }
                }

                return 0;
            }
        }

        private string IpEquipo => Request.UserHostAddress ?? "127.0.0.1";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificación estricta de autenticación y rol RBAC
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Vista/Auth/Login.aspx");
                return;
            }

            string rol = Session["Rol"]?.ToString()?.ToLower() ?? "";
            if (rol != "super administrador" && rol != "superadministrador" && rol != "administrador")
            {
                // Usuario sin privilegios administrativos (ej: Guardia)
                Response.Redirect("~/Vista/Monitoreo/ControlAcceso.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarRoles();
                CargarUsuarios();
                CargarMetricas();
                CargarActividad();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string tab = string.IsNullOrEmpty(hfTabActivo.Value) ? "usuarios" : hfTabActivo.Value;
            string script = $"cambiarPestana('{tab}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "AjustarTabActivo", script, true);
        }

        // ============================================
        // CARGA DE DATOS Y FILTROS
        // ============================================

        private void CargarRoles()
        {
            try
            {
                var roles = usuariosL.ListarRoles();

                ddlFiltroRol.DataSource = roles;
                ddlFiltroRol.DataTextField = "Nombre";
                ddlFiltroRol.DataValueField = "Id";
                ddlFiltroRol.DataBind();
                ddlFiltroRol.Items.Insert(0, new ListItem("-- Todos los roles --", "0"));

                ddlFiltroRolInactivo.DataSource = roles;
                ddlFiltroRolInactivo.DataTextField = "Nombre";
                ddlFiltroRolInactivo.DataValueField = "Id";
                ddlFiltroRolInactivo.DataBind();
                ddlFiltroRolInactivo.Items.Insert(0, new ListItem("-- Todos los roles --", "0"));

                ddlFiltroRolActividad.DataSource = roles;
                ddlFiltroRolActividad.DataTextField = "Nombre";
                ddlFiltroRolActividad.DataValueField = "Id";
                ddlFiltroRolActividad.DataBind();
                ddlFiltroRolActividad.Items.Insert(0, new ListItem("-- Todos los roles --", "0"));

                ddlModalRol.DataSource = roles;
                ddlModalRol.DataTextField = "Nombre";
                ddlModalRol.DataValueField = "Id";
                ddlModalRol.DataBind();
                ddlModalRol.Items.Insert(0, new ListItem("-- Seleccione Rol --", "0"));
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar los roles: " + ex.Message);
            }
        }

        private void CargarUsuarios()
        {
            try
            {
                // 1. Cargar Usuarios Activos (Pestaña 1)
                string filtro = txtBuscarUsuario.Text.Trim();
                int? idRol = null;
                if (int.TryParse(ddlFiltroRol.SelectedValue, out int rolVal) && rolVal > 0)
                {
                    idRol = rolVal;
                }

                var usuarios = usuariosL.ListarUsuarios(filtro, idRol, soloActivos: true);
                lvUsuarios.DataSource = usuarios;
                lvUsuarios.DataBind();

                // 2. Cargar Cuentas Desactivadas (Pestaña 2)
                CargarUsuariosInactivos();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar usuarios: " + ex.Message);
            }
        }

        private void CargarUsuariosInactivos()
        {
            try
            {
                string filtroInactivo = txtBuscarInactivo.Text.Trim();
                int? idRolInactivo = null;
                if (int.TryParse(ddlFiltroRolInactivo.SelectedValue, out int rolInactVal) && rolInactVal > 0)
                {
                    idRolInactivo = rolInactVal;
                }

                var inactivos = usuariosL.ListarUsuarios(filtroInactivo, idRolInactivo, soloActivos: false);
                lvUsuariosInactivos.DataSource = inactivos;
                lvUsuariosInactivos.DataBind();

                // Actualizar badge contador de cuentas desactivadas
                var totalInactivos = usuariosL.ListarUsuarios(null, null, soloActivos: false).Count;
                badgeInactivosCount.InnerText = totalInactivos.ToString();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar cuentas desactivadas: " + ex.Message);
            }
        }

        private void CargarMetricas()
        {
            try
            {
                var metricas = usuariosL.ObtenerMetricasResumen();
                lblKpiTotalUsuarios.InnerText = metricas.totalRegistrados.ToString("N0");
                lblKpiActivos.InnerText = metricas.totalActivos.ToString("N0");
                lblKpiEnLinea.InnerText = metricas.enLinea.ToString("N0");
                lblKpiSesionesHoy.InnerText = metricas.sesionesHoy.ToString("N0");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al calcular métricas: " + ex.Message);
            }
        }

        private void CargarActividad()
        {
            try
            {
                string filtroUsuario = txtFiltroActividad.Text.Trim();
                int? idRol = null;
                if (int.TryParse(ddlFiltroRolActividad.SelectedValue, out int r) && r > 0)
                {
                    idRol = r;
                }

                string estado = ddlFiltroEstadoSesion.SelectedValue;

                DateTime? fechaDesde = null;
                if (!string.IsNullOrEmpty(txtFechaDesde.Text) && DateTime.TryParse(txtFechaDesde.Text, out DateTime fd))
                {
                    fechaDesde = fd;
                }

                DateTime? fechaHasta = null;
                if (!string.IsNullOrEmpty(txtFechaHasta.Text) && DateTime.TryParse(txtFechaHasta.Text, out DateTime fh))
                {
                    fechaHasta = fh.AddDays(1).AddSeconds(-1);
                }

                var actividad = usuariosL.ObtenerActividadUsuarios(filtroUsuario, idRol, estado, fechaDesde, fechaHasta);
                lvActividad.DataSource = actividad;
                lvActividad.DataBind();
            }
            catch (Exception ex)
            {
                MostrarAlerta("error", "Error", "Error al cargar monitor de actividad: " + ex.Message);
            }
        }

        // ============================================
        // EVENTOS DE PESTAÑA USUARIOS ACTIVOS
        // ============================================

        protected void btnBuscarUsuarios_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "usuarios";
            CargarUsuarios();
        }

        protected void btnLimpiarUsuarios_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "usuarios";
            txtBuscarUsuario.Text = "";
            ddlFiltroRol.SelectedIndex = 0;
            CargarUsuarios();
        }

        protected void btnAbrirModalNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Vista/Administracion/RegistrarUsuario.aspx");
        }

        protected void lvUsuarios_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            hfTabActivo.Value = "usuarios";
            if (!int.TryParse(e.CommandArgument?.ToString(), out int idUsuario))
                return;

            if (e.CommandName == "Editar")
            {
                Response.Redirect($"~/Vista/Administracion/EditarUsuario.aspx?id={idUsuario}");
            }
            else if (e.CommandName == "ToggleEstado" || e.CommandName == "Desactivar")
            {
                var res = usuariosL.CambiarEstadoUsuario(idUsuario, false, IdUsuarioAuditor, IpEquipo);

                if (res.ok)
                {
                    MostrarAlerta("success", "Usuario Desactivado", res.mensaje);
                    CargarUsuarios();
                    CargarMetricas();
                }
                else
                {
                    MostrarAlerta("warning", "Atención", res.mensaje);
                }
            }
        }

        protected void lvUsuarios_ItemDataBound(object sender, ListViewItemEventArgs e)
        {
            if (e.Item.ItemType == ListViewItemType.DataItem)
            {
                var item = (ListViewDataItem)e.Item;
                if (item.DataItem is Usuario usuario)
                {
                    var btnToggle = item.FindControl("btnToggleEstado") as LinkButton;
                    if (btnToggle != null)
                    {
                        btnToggle.CssClass = "btn btn-sm btn-outline-danger";
                        btnToggle.ToolTip = "Desactivar usuario no deseado";
                        btnToggle.OnClientClick = "return confirm('¿Está seguro de desactivar este usuario? Se cerrará su sesión activa y no podrá ingresar al sistema.');";
                        btnToggle.Text = "<i class=\"bi bi-person-x-fill me-1\"></i> Desactivar";
                    }
                }
            }
        }

        // ============================================
        // EVENTOS DE PESTAÑA CUENTAS DESACTIVADAS
        // ============================================

        protected void btnBuscarInactivos_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "inactivos";
            CargarUsuariosInactivos();
        }

        protected void btnLimpiarInactivos_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "inactivos";
            txtBuscarInactivo.Text = "";
            ddlFiltroRolInactivo.SelectedIndex = 0;
            CargarUsuariosInactivos();
        }

        protected void lvUsuariosInactivos_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            hfTabActivo.Value = "inactivos";
            if (!int.TryParse(e.CommandArgument?.ToString(), out int idUsuario))
                return;

            if (e.CommandName == "Editar")
            {
                Response.Redirect($"~/Vista/Administracion/EditarUsuario.aspx?id={idUsuario}");
            }
            else if (e.CommandName == "Reactivar")
            {
                var res = usuariosL.CambiarEstadoUsuario(idUsuario, true, IdUsuarioAuditor, IpEquipo);

                if (res.ok)
                {
                    MostrarAlerta("success", "¡Cuenta Reactivada!", res.mensaje);
                    CargarUsuarios();
                    CargarMetricas();
                }
                else
                {
                    MostrarAlerta("warning", "Atención", res.mensaje);
                }
            }
        }

        private void AbrirModalParaEdicion(int idUsuario)
        {
            Usuario u = usuariosL.ObtenerPorId(idUsuario);
            if (u == null)
            {
                MostrarAlerta("error", "No encontrado", "El usuario seleccionado no existe.");
                return;
            }

            hfIdUsuarioEdit.Value = u.Id.ToString();
            txtModalNombre.Text = u.Nombre;
            txtModalEmail.Text = u.Email;
            txtModalClave.Text = "";
            ddlModalRol.SelectedValue = u.IdRol.ToString();
            chkModalActivo.Checked = u.Activo;

            lblTituloModal.Text = "Editar Usuario: " + u.Nombre;
            smallClaveAviso.InnerText = "Dejar en blanco si desea conservar la contraseña actual.";

            ScriptManager.RegisterStartupScript(this, GetType(), "AbrirModal", "abrirModalUsuario();", true);
        }

        protected void btnGuardarUsuario_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "usuarios";
            int idUsuario = 0;
            int.TryParse(hfIdUsuarioEdit.Value, out idUsuario);

            string nombre = txtModalNombre.Text.Trim();
            string email = txtModalEmail.Text.Trim();
            int.TryParse(ddlModalRol.SelectedValue, out int idRol);
            string clave = txtModalClave.Text;
            bool activo = chkModalActivo.Checked;

            Usuario usuario = new Usuario
            {
                Id = idUsuario,
                Nombre = nombre,
                Email = email,
                IdRol = idRol,
                Activo = activo
            };

            if (idUsuario == 0)
            {
                // Registro de nuevo usuario
                var res = usuariosL.RegistrarUsuario(usuario, clave, IdUsuarioAuditor, IpEquipo);
                if (res.ok)
                {
                    MostrarAlerta("success", "¡Usuario Registrado!", res.mensaje);
                    ScriptManager.RegisterStartupScript(this, GetType(), "CerrarModal", "cerrarModalUsuario();", true);
                    LimpiarModal();
                    CargarUsuarios();
                    CargarMetricas();
                }
                else
                {
                    MostrarAlerta("error", "Validación", res.mensaje);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ReabrirModal", "abrirModalUsuario();", true);
                }
            }
            else
            {
                // Actualización de usuario existente
                var res = usuariosL.ActualizarUsuario(usuario, clave, IdUsuarioAuditor, IpEquipo);
                if (res.ok)
                {
                    MostrarAlerta("success", "¡Usuario Actualizado!", res.mensaje);
                    ScriptManager.RegisterStartupScript(this, GetType(), "CerrarModal", "cerrarModalUsuario();", true);
                    LimpiarModal();
                    CargarUsuarios();
                    CargarMetricas();
                }
                else
                {
                    MostrarAlerta("error", "Validación", res.mensaje);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ReabrirModal", "abrirModalUsuario();", true);
                }
            }
        }

        private void LimpiarModal()
        {
            hfIdUsuarioEdit.Value = "0";
            txtModalNombre.Text = "";
            txtModalEmail.Text = "";
            txtModalClave.Text = "";
            if (ddlModalRol.Items.Count > 0)
                ddlModalRol.SelectedIndex = 0;
            chkModalActivo.Checked = true;
        }

        // ============================================
        // EVENTOS DE PESTAÑA ACTIVIDAD
        // ============================================

        protected void btnFiltrarActividad_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "actividad";
            CargarActividad();
        }

        protected void btnLimpiarActividad_Click(object sender, EventArgs e)
        {
            hfTabActivo.Value = "actividad";
            txtFiltroActividad.Text = "";
            ddlFiltroRolActividad.SelectedIndex = 0;
            ddlFiltroEstadoSesion.SelectedIndex = 0;
            txtFechaDesde.Text = "";
            txtFechaHasta.Text = "";
            CargarActividad();
        }

        // ============================================
        // ALERTA Y UTILIDADES
        // ============================================

        private void MostrarAlerta(string icono, string titulo, string mensaje)
        {
            string safeIcon = HttpUtility.JavaScriptStringEncode(icono ?? "info");
            string safeTitle = HttpUtility.JavaScriptStringEncode(titulo ?? "");
            string safeMsg = HttpUtility.JavaScriptStringEncode(mensaje ?? "");

            string script = $@"
                Swal.fire({{
                    icon: '{safeIcon}',
                    title: '{safeTitle}',
                    text: '{safeMsg}',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonColor: '#00ffc8'
                }});
            ";

            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString(), script, true);
        }

        // ============================================
        // HELPERS PARA DATA BINDING EN VISTA (.ASPX)
        // ============================================

        public string ObtenerInicial(object nombreObj)
        {
            string nombre = nombreObj?.ToString()?.Trim();
            if (string.IsNullOrEmpty(nombre)) return "U";
            return nombre.Substring(0, 1).ToUpper();
        }

        public string ObtenerNombreRol(object rolObj)
        {
            if (rolObj is TipoRol r && !string.IsNullOrEmpty(r.Nombre))
                return r.Nombre;
            return "Sin rol";
        }

        public string ObtenerClaseBadgeRol(object rolObj)
        {
            string nombre = ObtenerNombreRol(rolObj).ToLower();
            return nombre.Contains("admin") ? "badge-military badge-role-admin" : "badge-military badge-role-guard";
        }

        public string ObtenerClaseBadgeEstado(object activoObj)
        {
            bool activo = activoObj != null && Convert.ToBoolean(activoObj);
            return activo ? "badge-military badge-active" : "badge-military badge-inactive";
        }

        public string ObtenerTextoEstado(object activoObj)
        {
            bool activo = activoObj != null && Convert.ToBoolean(activoObj);
            return activo ? "Activo" : "Desactivado";
        }

        public string FormatearUltimoAcceso(object fechaObj)
        {
            if (fechaObj != null && DateTime.TryParse(fechaObj.ToString(), out DateTime fecha))
            {
                return fecha.ToString("dd/MM/yyyy HH:mm");
            }
            return "<span style=\"color: rgba(255,255,255,0.3);\">Sin registro</span>";
        }

        public string ObtenerClaseBadgeRolActividad(object rolNombreObj)
        {
            string nombre = rolNombreObj?.ToString()?.ToLower() ?? "";
            return nombre.Contains("admin") ? "badge-military badge-role-admin" : "badge-military badge-role-guard";
        }

        public string FormatearFecha(object fechaObj)
        {
            if (fechaObj != null && DateTime.TryParse(fechaObj.ToString(), out DateTime fecha))
            {
                return fecha.ToString("dd/MM/yyyy HH:mm:ss");
            }
            return "-";
        }

        public string FormatearFechaFin(object fechaFinObj)
        {
            if (fechaFinObj != null && DateTime.TryParse(fechaFinObj.ToString(), out DateTime fecha))
            {
                return fecha.ToString("dd/MM/yyyy HH:mm:ss");
            }
            return "<span style=\"color: #00ffc8;\"><span class=\"pulse-dot me-1\"></span> Sesión activa</span>";
        }

        public string ObtenerClaseBadgeSesion(object estaEnLineaObj)
        {
            bool enLinea = estaEnLineaObj != null && Convert.ToBoolean(estaEnLineaObj);
            return enLinea ? "badge-military badge-online" : "badge-military badge-offline";
        }
    }
}
