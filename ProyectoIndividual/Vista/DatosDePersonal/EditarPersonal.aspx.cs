using ProyectoIndividual.Datos;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Path = System.IO.Path;

namespace ProyectoIndividual.Vista.Pages
{
    public partial class EditarPersonal : System.Web.UI.Page
    {
        private readonly EditarL EL = new EditarL();
        private RegistroPersonaD RPD = new RegistroPersonaD();
        int id = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("~/Vista/DatosDePersonal/ListadoPersonal.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarUnidades();
                CargarTipos();
                CargarRangosInicial();
                CargarDatos();
            }
        }

        public void CargarUnidades()
        {
            ddlUnidad.DataSource = RPD.MtListarUnidades();
            ddlUnidad.DataTextField = "Nombre";
            ddlUnidad.DataValueField = "Id";
            ddlUnidad.DataBind();
        }

        public void CargarTipos()
        {
            ddlTipo.DataSource = RPD.MtListarTiposPersonal();
            ddlTipo.DataTextField = "Nombre";
            ddlTipo.DataValueField = "Id";
            ddlTipo.DataBind();
        }

        private void CargarRangosInicial()
        {
            ddlRango.Items.Clear();
            ddlRango.Items.Insert(0, new ListItem("Seleccione tipo primero", ""));
        }

        public void CargarDatos()
        {
            Personal P = EL.ObtenerPPorId(id);
            if (P == null)
            {
                Response.Redirect("~/Vista/DatosDePersonal/ListadoPersonal.aspx");
                return;
            }

            // ===== ASIGNAR EL ID DEL PERSONAL AL LITERAL =====
            litIdPersonal.Text = id.ToString();

            txtDocumento.Text = P.CedulaCivil;
            txtCedulaMilitar.Text = P.CedulaMilitar;
            txtNombres.Text = P.Nombres;
            txtApellidos.Text = P.Apellidos;
            txtCorreo.Text = P.Correo;
            txtTelefono.Text = P.Telefono;

            ddlUnidad.SelectedValue = P.Unidad.Id.ToString();
            ddlTipo.SelectedValue = P.TipoPersonal.Id.ToString();

            // Cargar rangos según el tipo
            ddlRango.DataSource = EL.ListarRangosPorTipo(P.TipoPersonal.Id);
            ddlRango.DataTextField = "Nombre";
            ddlRango.DataValueField = "Id";
            ddlRango.DataBind();

            if (ddlRango.Items.Count > 0)
                ddlRango.Items.Insert(0, new ListItem("Seleccione rango", ""));
            else
                ddlRango.Items.Insert(0, new ListItem("Sin rangos disponibles", ""));

            // Seleccionar el rango actual del personal
            if (P.Rango != null)
            {
                ListItem itemRango = ddlRango.Items.FindByValue(P.Rango.Id.ToString());
                if (itemRango != null)
                    itemRango.Selected = true;
            }

            // Cargar foto y configurar controles de remoción
            bool tieneFotoPersonalizada = !string.IsNullOrEmpty(P.Foto) &&
                                          !P.Foto.Equals("default.png", StringComparison.OrdinalIgnoreCase) &&
                                          !P.Foto.Equals("sinfoto.png", StringComparison.OrdinalIgnoreCase);

            if (tieneFotoPersonalizada)
            {
                imgPreview.ImageUrl = "~/imagenes/" + P.Foto;
                lblEstadoFoto.Text = "Foto Biométrica Registrada";
                lblEstadoFoto.CssClass = "badge bg-success mt-2 d-block";
                btnRemoverFoto.Visible = true;
                chkRemoverFoto.Visible = true;
                chkRemoverFoto.Checked = false;
            }
            else
            {
                imgPreview.ImageUrl = "~/imagenes/default.png";
                lblEstadoFoto.Text = "Foto Predeterminada (Sin Biometría)";
                lblEstadoFoto.CssClass = "badge bg-secondary mt-2 d-block";
                btnRemoverFoto.Visible = false;
                chkRemoverFoto.Visible = false;
                chkRemoverFoto.Checked = false;
            }
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRango.Items.Clear();

            if (string.IsNullOrEmpty(ddlTipo.SelectedValue))
            {
                ddlRango.Items.Insert(0, new ListItem("Seleccione tipo primero", ""));
                return;
            }

            int idTipo = int.Parse(ddlTipo.SelectedValue);
            var listaRangos = EL.ListarRangosPorTipo(idTipo);

            ddlRango.DataSource = listaRangos;
            ddlRango.DataTextField = "Nombre";
            ddlRango.DataValueField = "Id";
            ddlRango.DataBind();

            if (listaRangos.Count > 0)
                ddlRango.Items.Insert(0, new ListItem("Seleccione rango", ""));
            else
                ddlRango.Items.Insert(0, new ListItem("Sin rangos disponibles", ""));
        }

        protected void btnRemoverFoto_Click(object sender, EventArgs e)
        {
            try
            {
                var (ok, mensaje) = EL.RemoverFotoPersonal(id);
                if (ok)
                {
                    CargarDatos();
                    MostrarSwal("Fotografía Removida", mensaje, "success");
                }
                else
                {
                    MostrarSwal("Error", mensaje, "error");
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Ocurrió un error al remover la fotografía: " + ex.Message, "error");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string foto = null;

                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(txtNombres.Text))
                {
                    MostrarSwal("Error", "El campo Nombres es obligatorio.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtApellidos.Text))
                {
                    MostrarSwal("Error", "El campo Apellidos es obligatorio.", "error");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    MostrarSwal("Error", "El campo Correo es obligatorio.", "error");
                    return;
                }

                // Validar formato de correo
                if (!EsEmailValido(txtCorreo.Text))
                {
                    MostrarSwal("Error", "El formato del correo no es válido.", "error");
                    return;
                }

                Personal pActual = EL.ObtenerPPorId(id);
                string docIdentidad = (!string.IsNullOrWhiteSpace(txtDocumento.Text) 
                    ? txtDocumento.Text.Trim() 
                    : (!string.IsNullOrWhiteSpace(txtCedulaMilitar.Text) 
                        ? txtCedulaMilitar.Text.Trim() 
                        : pActual?.CedulaCivil ?? id.ToString())).Replace(" ", "_");

                // Verificar si se solicitó remover la foto mediante el checkbox
                if (chkRemoverFoto.Checked && !fuFoto.HasFile && string.IsNullOrWhiteSpace(hfFotoEditadaBase64.Value))
                {
                    var (okRem, msgRem) = EL.RemoverFotoPersonal(id);
                    if (!okRem)
                    {
                        MostrarSwal("Error", "No se pudo remover la fotografía actual: " + msgRem, "error");
                        return;
                    }
                    foto = "default.png";
                }
                else
                {
                    byte[] imagenBytes = null;
                    string ext = ".jpg";

                    if (fuFoto.HasFile)
                    {
                        try
                        {
                            string extTmp = System.IO.Path.GetExtension(fuFoto.FileName).ToLower();
                            if (extTmp == ".jpg" || extTmp == ".jpeg" || extTmp == ".png")
                            {
                                ext = extTmp;
                                string rutaCompleta = Server.MapPath("~/imagenes/");
                                if (!System.IO.Directory.Exists(rutaCompleta))
                                {
                                    System.IO.Directory.CreateDirectory(rutaCompleta);
                                }
                                string nombreArchivo = docIdentidad + ext;
                                string path = System.IO.Path.Combine(rutaCompleta, nombreArchivo);
                                fuFoto.SaveAs(path);
                                imagenBytes = System.IO.File.ReadAllBytes(path);
                                foto = nombreArchivo;
                            }
                            else
                            {
                                MostrarSwal("Error", "Formato de imagen no válido. Use JPG, JPEG o PNG.", "error");
                                return;
                            }
                        }
                        catch (Exception exFu)
                        {
                            System.Diagnostics.Debug.WriteLine("Error al guardar archivo en edición: " + exFu.Message);
                        }
                    }

                    // Si no vino por fuFoto pero hay respaldo en Base64
                    if (imagenBytes == null && !string.IsNullOrWhiteSpace(hfFotoEditadaBase64.Value))
                    {
                        try
                        {
                            string data = hfFotoEditadaBase64.Value;
                            if (data.StartsWith("data:image/png", StringComparison.OrdinalIgnoreCase))
                            {
                                ext = ".png";
                            }
                            else
                            {
                                ext = ".jpg";
                            }

                            if (data.Contains(","))
                            {
                                data = data.Substring(data.IndexOf(",") + 1);
                            }
                            imagenBytes = Convert.FromBase64String(data);
                            string rutaCompleta = Server.MapPath("~/imagenes/");
                            if (!System.IO.Directory.Exists(rutaCompleta))
                            {
                                System.IO.Directory.CreateDirectory(rutaCompleta);
                            }
                            string nombreArchivo = docIdentidad + ext;
                            string path = System.IO.Path.Combine(rutaCompleta, nombreArchivo);
                            System.IO.File.WriteAllBytes(path, imagenBytes);
                            foto = nombreArchivo;
                        }
                        catch (Exception exB64)
                        {
                            System.Diagnostics.Debug.WriteLine("Error al guardar Base64 en edición: " + exB64.Message);
                        }
                    }

                    // Si se actualizó la imagen, sincronizar captura facial para biometría
                    if (imagenBytes != null && imagenBytes.Length > 0)
                    {
                        try
                        {
                            string rutaCapturas = Path.Combine(RutaBiometrica.RutaCapturas, docIdentidad);
                            if (System.IO.Directory.Exists(rutaCapturas))
                            {
                                System.IO.Directory.Delete(rutaCapturas, true);
                            }
                            System.IO.Directory.CreateDirectory(rutaCapturas);
                            string rutaDestinoCap = System.IO.Path.Combine(rutaCapturas, $"{docIdentidad}_1.jpg");

                            using (var ms = new System.IO.MemoryStream(imagenBytes))
                            using (var imgOriginal = System.Drawing.Image.FromStream(ms))
                            using (var bmp = new System.Drawing.Bitmap(imgOriginal.Width, imgOriginal.Height))
                            {
                                using (var g = System.Drawing.Graphics.FromImage(bmp))
                                {
                                    g.Clear(System.Drawing.Color.White);
                                    g.DrawImage(imgOriginal, 0, 0, imgOriginal.Width, imgOriginal.Height);
                                }
                                bmp.Save(rutaDestinoCap, System.Drawing.Imaging.ImageFormat.Jpeg);
                            }

                            // Entrenar modelo proactivamente
                            try
                            {
                                ReconocimientoFacialD.CargarDependenciasNativas();
                                var recL = new ReconocimientoFacialL();
                                recL.InicializarModeloConFotosExistentes();
                            }
                            catch (Exception exTrain)
                            {
                                System.Diagnostics.Debug.WriteLine("Error re-entrenando en edición: " + exTrain.Message);
                            }
                        }
                        catch (Exception exCap)
                        {
                            System.Diagnostics.Debug.WriteLine("Error al guardar captura facial en edición: " + exCap.Message);
                        }
                    }
                }

                var personal = new Personal
                {
                    Id = id,
                    CedulaCivil = !string.IsNullOrWhiteSpace(txtDocumento.Text) ? txtDocumento.Text.Trim() : (pActual?.CedulaCivil ?? ""),
                    CedulaMilitar = !string.IsNullOrWhiteSpace(txtCedulaMilitar.Text) ? txtCedulaMilitar.Text.Trim() : (pActual?.CedulaMilitar ?? ""),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Foto = foto,
                    Unidad = new Unidad { Id = int.Parse(ddlUnidad.SelectedValue) },
                    TipoPersonal = new TipoPersonal { Id = int.Parse(ddlTipo.SelectedValue) },
                    Rango = string.IsNullOrWhiteSpace(ddlRango.SelectedValue) ? null : new Rango { Id = int.Parse(ddlRango.SelectedValue) }
                };

                var (ok, mensaje) = EL.ActualizarPersonal(personal);

                if (ok)
                {
                    hfFotoEditadaBase64.Value = "";
                    CargarDatos();
                    MostrarSwal("Éxito", mensaje, "success");
                }
                else
                {
                    MostrarSwal("Error", mensaje, "error");
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Ocurrió un error al guardar: " + ex.Message, "error");
            }
        }

        // ===== MÉTODOS AUXILIARES =====

        private bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void MostrarSwal(string titulo, string mensaje, string tipo)
        {
            string titEnc = System.Web.HttpUtility.JavaScriptStringEncode(titulo ?? "");
            string msgEnc = System.Web.HttpUtility.JavaScriptStringEncode(mensaje ?? "");
            string tipoEnc = System.Web.HttpUtility.JavaScriptStringEncode(tipo ?? "info");

            string script = $@"
                Swal.fire({{
                    title: '{titEnc}',
                    text: '{msgEnc}',
                    icon: '{tipoEnc}',
                    confirmButtonColor: '#d4af37',
                    background: '#0a0e17',
                    color: '#ffffff',
                    confirmButtonText: 'Aceptar'
                }});";

            ScriptManager.RegisterStartupScript(this, GetType(), "swal", script, true);
        }
    }
}