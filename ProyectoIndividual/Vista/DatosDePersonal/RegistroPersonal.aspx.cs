using ClosedXML.Excel;
using ProyectoIndividual.Logica;
using ProyectoIndividual.Modelo;
using ProyectoIndividual.Datos;
using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace ProyectoIndividual
{
    public partial class RegistroPersonal : System.Web.UI.Page
    {
        private RegistroMasivoL RML = new RegistroMasivoL();
        private ReportesL auditoriaL = new ReportesL();
        private ReconocimientoFacialL reconocimientoFacialL = new ReconocimientoFacialL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUnidades();
                CargarTipos();
                CargarRangosInicial();
            }
            RestaurarImagen();
        }

        public void CargarUnidades()
        {
            ddlUnidad.DataSource = RML.MtListarUnidades();
            ddlUnidad.DataTextField = "Nombre";
            ddlUnidad.DataValueField = "Id";
            ddlUnidad.DataBind();

            ddlUnidad.Items.Insert(0, new ListItem("Seleccione", ""));
        }

        public void CargarTipos()
        {
            ddlTipo.DataSource = RML.MtListarTiposPersonal();
            ddlTipo.DataTextField = "Nombre";
            ddlTipo.DataValueField = "Id";
            ddlTipo.DataBind();

            ddlTipo.Items.Insert(0, new ListItem("Seleccione", ""));
        }

        private void CargarRangosInicial()
        {
            ddlRango.Items.Clear();
            ddlRango.Items.Insert(0, new ListItem("Seleccione tipo primero", ""));
        }

        private void LimpiarCampos()
        {
            txtCedulaCivil.Text = "";
            txtCedulaMilitar.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            imgPreview.ImageUrl = "https://placehold.co/200x200/1a1a2e/00ffc8?text=Sin+Foto";
            ViewState["ImagenBase64"] = null;
            hfFotoCapturadaBase64.Value = "";
            hfFotoAnguloIzqBase64.Value = "";
            hfFotoAnguloDerBase64.Value = "";
        }

        private void RestaurarImagen()
        {
            try
            {
                if (!string.IsNullOrEmpty(hfFotoCapturadaBase64.Value))
                {
                    imgPreview.ImageUrl = hfFotoCapturadaBase64.Value;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al restaurar imagen: " + ex.Message);
            }
        }

        private byte[] ExtraerBytesBase64(string dataUrl)
        {
            if (string.IsNullOrWhiteSpace(dataUrl)) return null;
            try
            {
                string data = dataUrl;
                if (data.Contains(","))
                {
                    data = data.Substring(data.IndexOf(",") + 1);
                }
                return Convert.FromBase64String(data);
            }
            catch
            {
                return null;
            }
        }

        private string EscaparJs(string texto)
        {
            return HttpUtility.JavaScriptStringEncode(texto ?? "");
        }
        private void MostrarSwal(string titulo, string mensaje, string tipo)
        {
            string script = $@"
    Swal.fire({{
        title: '{EscaparJs(titulo)}',
        text: '{EscaparJs(mensaje)}',
        icon: '{tipo}',
        confirmButtonColor: '#198754'
    }});";

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                Guid.NewGuid().ToString(),
                script,
                true);
        }
        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlRango.Items.Clear();

            if (string.IsNullOrEmpty(ddlTipo.SelectedValue))
            {
                ddlRango.Items.Insert(0, new ListItem("Seleccione tipo primero", ""));
                return;
            }

            var lista = RML.MtListarRangosPorTipo(int.Parse(ddlTipo.SelectedValue));

            ddlRango.DataSource = lista;
            ddlRango.DataTextField = "Nombre";
            ddlRango.DataValueField = "Id";
            ddlRango.DataBind();

            if (lista.Count > 0)
                ddlRango.Items.Insert(0, new ListItem("Seleccione rango", ""));
            else
                ddlRango.Items.Insert(0, new ListItem("Sin rangos disponibles", ""));
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCedulaCivil.Text) ||
                    string.IsNullOrWhiteSpace(txtNombres.Text) ||
                    string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    MostrarSwal("Atención", "Campos obligatorios incompletos", "warning");
                    return;
                }

                if (string.IsNullOrEmpty(ddlUnidad.SelectedValue) ||
                    string.IsNullOrEmpty(ddlTipo.SelectedValue))
                {
                    MostrarSwal("Atención", "Debe seleccionar unidad y tipo", "warning");
                    return;
                }

                // Validar formato de correo
                if (!EsEmailValido(txtCorreo.Text))
                {
                    MostrarSwal("Atención", "El correo electrónico no tiene un formato válido", "warning");
                    return;
                }

                // ==== GUARDAR FOTO EN DOS LUGARES (CÁMARA O ARCHIVO) CON CÉDULA DISTINTIVA ====
                string nombreFoto = "default.png";
                byte[] imagenBytes = null;
                string docIdentidad = (!string.IsNullOrWhiteSpace(txtCedulaCivil.Text) ? txtCedulaCivil.Text.Trim() : txtCedulaMilitar.Text.Trim()).Replace(" ", "_");

                if (fuFoto.HasFile)
                {
                    try
                    {
                        string ext = Path.GetExtension(fuFoto.FileName).ToLower();
                        if (ext == ".jpg" || ext == ".png" || ext == ".jpeg")
                        {
                            nombreFoto = docIdentidad + ext;
                            string ruta = Server.MapPath("~/imagenes/");
                            if (!Directory.Exists(ruta))
                            {
                                Directory.CreateDirectory(ruta);
                            }
                            string path = Path.Combine(ruta, nombreFoto);
                            fuFoto.SaveAs(path);
                            imagenBytes = File.ReadAllBytes(path);
                        }
                    }
                    catch (Exception exFoto)
                    {
                        System.Diagnostics.Debug.WriteLine("Error al guardar foto desde fuFoto: " + exFoto.Message);
                    }
                }

                // Si no vino por fuFoto o fuFoto no tenía archivo, recuperar desde hfFotoCapturadaBase64 (cámara o archivo previo a postback)
                if (imagenBytes == null && !string.IsNullOrWhiteSpace(hfFotoCapturadaBase64.Value))
                {
                    try
                    {
                        string data = hfFotoCapturadaBase64.Value;
                        string ext = ".jpg";
                        if (data.StartsWith("data:image/png", StringComparison.OrdinalIgnoreCase))
                        {
                            ext = ".png";
                        }
                        else if (data.StartsWith("data:image/jpeg", StringComparison.OrdinalIgnoreCase) || data.StartsWith("data:image/jpg", StringComparison.OrdinalIgnoreCase))
                        {
                            ext = ".jpg";
                        }

                        if (data.Contains(","))
                        {
                            data = data.Substring(data.IndexOf(",") + 1);
                        }
                        imagenBytes = Convert.FromBase64String(data);
                        nombreFoto = docIdentidad + ext;
                        string ruta = Server.MapPath("~/imagenes/");
                        if (!Directory.Exists(ruta))
                        {
                            Directory.CreateDirectory(ruta);
                        }
                        string path = Path.Combine(ruta, nombreFoto);
                        File.WriteAllBytes(path, imagenBytes);
                    }
                    catch (Exception exFoto)
                    {
                        System.Diagnostics.Debug.WriteLine("Error al guardar foto desde Base64: " + exFoto.Message);
                    }
                }

                // Recuperar fotos adicionales si se utilizó enrolamiento multi-ángulo
                byte[] imagenIzqBytes = ExtraerBytesBase64(hfFotoAnguloIzqBase64.Value);
                byte[] imagenDerBytes = ExtraerBytesBase64(hfFotoAnguloDerBase64.Value);

                var personal = new Personal
                {
                    CedulaCivil = txtCedulaCivil.Text.Trim(),
                    CedulaMilitar = string.IsNullOrWhiteSpace(txtCedulaMilitar.Text) ? txtCedulaCivil.Text.Trim() : txtCedulaMilitar.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Foto = nombreFoto,
                    CodigoAcceso = txtCedulaCivil.Text.Trim(),

                    Unidad = new Unidad
                    {
                        Id = int.Parse(ddlUnidad.SelectedValue)
                    },

                    TipoPersonal = new TipoPersonal
                    {
                        Id = int.Parse(ddlTipo.SelectedValue)
                    },

                    Rango = string.IsNullOrEmpty(ddlRango.SelectedValue) ? null : new Rango
                    {
                        Id = int.Parse(ddlRango.SelectedValue)
                    }
                };

                var resultado = RML.MtInsertarPersonal(personal);

                if (resultado.ok)
                {
                    // ==== GUARDAR FOTOS MULTI-ÁNGULO PARA RECONOCIMIENTO FACIAL Y RE-ENTRENAR ====
                    var listaFotos = new System.Collections.Generic.List<byte[]>();
                    if (imagenBytes != null && imagenBytes.Length > 0) listaFotos.Add(imagenBytes);
                    if (imagenIzqBytes != null && imagenIzqBytes.Length > 0) listaFotos.Add(imagenIzqBytes);
                    if (imagenDerBytes != null && imagenDerBytes.Length > 0) listaFotos.Add(imagenDerBytes);

                    if (listaFotos.Count > 0)
                    {
                        try
                        {
                            var resEnrol = reconocimientoFacialL.GuardarCapturasMultiples(docIdentidad, listaFotos);
                            System.Diagnostics.Debug.WriteLine($"Enrolamiento facial militar ({listaFotos.Count} muestras): {resEnrol.mensaje}");
                        }
                        catch (Exception exEnt)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error enrolando muestras faciales: {exEnt.Message}");
                        }
                    }

                    Auditoria auditoria = new Auditoria
                    {
                        IdUsuario = Session["IdUsuario"] != null
                            ? Convert.ToInt32(Session["IdUsuario"])
                            : 1,
                        Modulo = "Personal",
                        Accion = "CREAR",
                        Descripcion = $"Se registró el personal {personal.Nombres} {personal.Apellidos}",
                        IpEquipo = Request.UserHostAddress
                    };

                    auditoriaL.RegistrarAuditoria(auditoria);

                    MostrarSwal("Registro exitoso", resultado.mensaje, "success");
                    LimpiarCampos();
                    ViewState["ImagenBase64"] = null;
                }
                else
                {
                    MostrarSwal("No fue posible el registro", resultado.mensaje, "warning");
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", ex.Message, "error");
            }
        }

        protected void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!fuExcel.HasFile)
                {
                    MostrarSwal("Atención", "Selecciona un archivo Excel antes de continuar.", "warning");
                    return;
                }

                if (!fuExcel.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    MostrarSwal("Error", "Solo se aceptan archivos .xlsx", "error");
                    return;
                }

                pnlError.Visible = false;
                pnlExito.Visible = false;

                using (Stream stream = fuExcel.FileContent)
                {
                    var (resultado, errorGlobal) = RML.ProcesarExcel(stream);

                    if (errorGlobal != null)
                    {
                        litError.Text = errorGlobal;
                        pnlError.Visible = true;
                        MostrarSwal("Error en el archivo", errorGlobal, "error");

                        auditoriaL.RegistrarAuditoria(new Auditoria
                        {
                            IdUsuario = Session["IdUsuario"] != null ? Convert.ToInt32(Session["IdUsuario"]) : 1,
                            Modulo = "Personal",
                            Accion = "CARGA_MASIVA_ERROR",
                            Descripcion = errorGlobal,
                            IpEquipo = Request.UserHostAddress
                        });
                        return;
                    }

                    if (!resultado.Exitoso)
                    {
                        litError.Text = resultado.Mensaje;
                        pnlError.Visible = true;
                        MostrarSwal("Lote cancelado", resultado.Mensaje, "error");

                        auditoriaL.RegistrarAuditoria(new Auditoria
                        {
                            IdUsuario = Session["IdUsuario"] != null ? Convert.ToInt32(Session["IdUsuario"]) : 1,
                            Modulo = "Personal",
                            Accion = "CARGA_MASIVA_CANCELADA",
                            Descripcion = resultado.Mensaje,
                            IpEquipo = Request.UserHostAddress
                        });
                        return;
                    }

                    // Éxito
                    litExito.Text = resultado.Mensaje;
                    pnlExito.Visible = true;
                    MostrarSwal("¡Listo!", resultado.Mensaje, "success");

                    auditoriaL.RegistrarAuditoria(new Auditoria
                    {
                        IdUsuario = Session["IdUsuario"] != null ? Convert.ToInt32(Session["IdUsuario"]) : 1,
                        Modulo = "Personal",
                        Accion = "CARGA_MASIVA_EXITOSA",
                        Descripcion = resultado.Mensaje,
                        IpEquipo = Request.UserHostAddress
                    });
                }
            }
            catch (Exception ex)
            {
                litError.Text = "Error inesperado: " + ex.Message;
                pnlError.Visible = true;
                MostrarSwal("Error", ex.Message, "error");
            }
        }

        protected void btnPlantilla_Click(object sender, EventArgs e)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Personal");

                    string[] headers = {
                        "CedulaCivil",
                        "CedulaMilitar",
                        "Nombres",
                        "Apellidos",
                        "Correo",
                        "Telefono",
                        "IdUnidad",
                        "IdTipoPersonal",
                        "IdRango",
                        "CodigoAcceso"
                    };

                    // Estilo de encabezado
                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = ws.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(52, 58, 64);
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(100, 100, 100);
                    }

                    // Agregar ejemplo de datos
                    ws.Cell(2, 1).Value = "1234567890";
                    ws.Cell(2, 2).Value = "123456789";
                    ws.Cell(2, 3).Value = "Juan";
                    ws.Cell(2, 4).Value = "Pérez";
                    ws.Cell(2, 5).Value = "juan.perez@ejercito.mil.co";
                    ws.Cell(2, 6).Value = "3216549870";
                    ws.Cell(2, 7).Value = "1";
                    ws.Cell(2, 8).Value = "1";
                    ws.Cell(2, 9).Value = "1";
                    ws.Cell(2, 10).Value = "ACC123";

                    ws.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        byte[] bytes = stream.ToArray();

                        Response.Clear();
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("Content-Disposition", "attachment; filename=PlantillaPersonal.xlsx");
                        Response.BinaryWrite(bytes);
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarSwal("Error", "Error al generar plantilla: " + ex.Message, "error");
            }
        }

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
    }
}