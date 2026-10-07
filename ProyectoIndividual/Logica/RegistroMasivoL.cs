using ExcelDataReader;
using ProyectoIndividual.Datos;
using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using static ProyectoIndividual.Datos.RegistroPersonaD;

namespace ProyectoIndividual.Logica
{
    public class RegistroMasivoL
    {
        private readonly RegistroPersonaD RPD = new RegistroPersonaD();

        public List<Unidad> MtListarUnidades()
        {
            return RPD.MtListarUnidades();
        }

        public List<TipoPersonal> MtListarTiposPersonal()
        {
            return RPD.MtListarTiposPersonal();
        }

        public List<Rango> MtListarRangosPorTipo(int idTipo)
        {
            return RPD.MtListarRangosPorTipo(idTipo);
        }
        public (bool ok, string mensaje) MtInsertarPersonal(Personal Nuevopersonal)
        {
            if (string.IsNullOrWhiteSpace(Nuevopersonal.CedulaCivil))
                return (false, "El número de documento es obligatorio.");

            if (string.IsNullOrWhiteSpace(Nuevopersonal.CedulaMilitar))
                return (false, "El número de cédula militar es obligatorio.");

            if (string.IsNullOrWhiteSpace(Nuevopersonal.Nombres))
                return (false, "El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(Nuevopersonal.Apellidos))
                return (false, "El apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(Nuevopersonal.Correo))
                return (false, "El correo es obligatorio.");

            if (Nuevopersonal.Unidad == null || Nuevopersonal.Unidad.Id <= 0)
                return (false, "Debe seleccionar una unidad.");

            if (Nuevopersonal.TipoPersonal == null || Nuevopersonal.TipoPersonal.Id <= 0)
                return (false, "Debe seleccionar un tipo de personal.");

            var existente = RPD.MtObtenerPorCedula(Nuevopersonal.CedulaCivil);

            if (existente != null)
            {
                return (false, "Ya existe una persona registrada con esa cédula.");
            }

            // Insertar en la base de datos
            string resultado = RPD.MtInsertarPersonal(Nuevopersonal);

            if (resultado == "OK")
                return (true, "Personal registrado correctamente.");

            return (false, resultado);
        }

        private static readonly string[] ColumnasEsperadas =
        {
            "CedulaCivil", "CedulaMilitar", "Nombres", "Apellidos", "Correo", "Telefono", "IdUnidad", "IdTipoPersonal", "IdRango", "CodigoAcceso"
        };

        public (ResultadoEXCL resultado, string errorGlobal) ProcesarExcel(Stream archivoStream)
        {
            var listaIngresados = new List<Personal>();
            var errores = new List<string>();

            try
            {
                using (var reader = ExcelReaderFactory.CreateReader(archivoStream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    });

                    if (result.Tables.Count == 0)
                        return (null, "El archivo no contiene hojas.");

                    DataTable dt = result.Tables[0];

                    if (dt.Rows.Count == 0)
                        return (null, "El archivo Excel no contiene filas.");

                    if (dt.Columns.Count != ColumnasEsperadas.Length)
                    {
                        return (null,
                            $"La plantilla debe contener exactamente {ColumnasEsperadas.Length} columnas.");
                    }

                    for (int i = 0; i < ColumnasEsperadas.Length; i++)
                    {
                        if (!dt.Columns[i].ColumnName.Trim().Equals(
                            ColumnasEsperadas[i],
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return (null,
                                $"La columna {i + 1} debería llamarse '{ColumnasEsperadas[i]}' y se encontró '{dt.Columns[i].ColumnName}'.");
                        }
                    }

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];

                        int fila = i + 2;

                        string cedula = row["CedulaCivil"]?.ToString().Trim();
                        string cedulaMilitar = row["CedulaMilitar"]?.ToString().Trim();
                        string nombres = row["Nombres"]?.ToString().Trim();
                        string apellidos = row["Apellidos"]?.ToString().Trim();
                        string correo = row["Correo"]?.ToString().Trim();
                        string telefono = row["Telefono"]?.ToString().Trim();                        
                        string codigo = row["CodigoAcceso"]?.ToString().Trim();

                        if (string.IsNullOrWhiteSpace(cedula))
                            continue;

                        if (string.IsNullOrWhiteSpace(cedulaMilitar))
                            cedulaMilitar = cedula;

                        if (string.IsNullOrWhiteSpace(nombres) ||
                            string.IsNullOrWhiteSpace(apellidos) ||
                            string.IsNullOrWhiteSpace(correo))
                        {
                            errores.Add($"Fila {fila}: faltan campos obligatorios.");
                            continue;
                        }

                        if (!int.TryParse(row["IdUnidad"].ToString(), out int idUnidad))
                        {
                            errores.Add($"Fila {fila}: IdUnidad inválido.");
                            continue;
                        }

                        if (!int.TryParse(row["IdTipoPersonal"].ToString(), out int idTipo))
                        {
                            errores.Add($"Fila {fila}: IdTipoPersonal inválido.");
                            continue;
                        }

                        int? idRango = null;

                        if (!string.IsNullOrWhiteSpace(row["IdRango"].ToString()))
                        {
                            if (!int.TryParse(row["IdRango"].ToString(), out int rango))
                            {
                                errores.Add($"Fila {fila}: IdRango inválido.");
                                continue;
                            }

                            idRango = rango;
                        }

                        listaIngresados.Add(new Personal
                        {
                            NumeroFila = fila,
                            CedulaCivil = cedula,
                            CedulaMilitar = cedulaMilitar,
                            Nombres = nombres,
                            Apellidos = apellidos,
                            Correo = correo,
                            Telefono = telefono,                            
                            CodigoAcceso = codigo,

                            Unidad = new Unidad
                            {
                                Id = idUnidad
                            },

                            TipoPersonal = new TipoPersonal
                            {
                                Id = idTipo
                            },

                            Rango = idRango.HasValue
                                ? new Rango
                                {
                                    Id = idRango.Value
                                }
                                : null
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return (null, "Error al leer el archivo: " + ex.Message);
            }

            if (errores.Count > 0)
            {
                return (null,
                    "Se encontraron errores en el archivo:\n• " +
                    string.Join("\n• ", errores));
            }

            if (listaIngresados.Count == 0)
                return (null, "No hay registros válidos para importar.");

            ResultadoEXCL resultado = RPD.MtInsertarPersonalMasivo(listaIngresados);

            return (resultado, null);
        }
    }
}