using ProyectoIndividual.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace ProyectoIndividual.Datos
{
    public class RegistroPersonaD
    {
        public Personal MtObtenerPorCedula(string cedulaCivil)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();

                string query = @"SELECT *
                         FROM Personal
                         WHERE CedulaCivil = @CedulaCivil";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CedulaCivil", cedulaCivil);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new Personal
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        CedulaCivil = dr["CedulaCivil"].ToString(),
                        CedulaMilitar = dr["CedulaMilitar"].ToString(),
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Activo = Convert.ToBoolean(dr["Activo"])
                    };
                }

                return null;
            }
        }
        public List<Unidad> MtListarUnidades()
        {
            List<Unidad> unidades = new List<Unidad>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "SELECT Id, Nombre FROM Unidad WHERE Activo = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    Unidad unidad = new Unidad
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombre = DR["Nombre"].ToString()
                    };
                    unidades.Add(unidad);
                }

            }
            return unidades;
        }
        public List<TipoPersonal> MtListarTiposPersonal()
        {
            List<TipoPersonal> tipos = new List<TipoPersonal>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = "SELECT Id, Nombre FROM TipoPersonal WHERE Activo = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    TipoPersonal tipo = new TipoPersonal
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombre = DR["Nombre"].ToString()
                    };
                    tipos.Add(tipo);
                }
            }
            return tipos;
        }
        public List<Rango> MtListarRangosPorTipo(int idTipo)
        {
            List<Rango> rangos = new List<Rango>();
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                string query = @"SELECT Id, Nombre FROM Rango WHERE IdTipoPersonal = @id AND Activo = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idTipo);
                SqlDataReader DR = cmd.ExecuteReader();

                while (DR.Read())
                {
                    Rango rango = new Rango
                    {
                        Id = Convert.ToInt32(DR["Id"]),
                        Nombre = DR["Nombre"].ToString()
                    };
                    rangos.Add(rango);
                }
            }
            return rangos;
        }
        public string MtInsertarPersonal(Personal personal)
        {
            try
            {
                using (SqlConnection con = ConexionDB.AbrirConexion())
                {
                    con.Open();
                    //Primero validar
                    string validar = @"SELECT SUM(CASE WHEN CedulaCivil = @doc THEN 1 ELSE 0 END) AS DocExiste,
                                SUM(CASE WHEN Correo = @correo THEN 1 ELSE 0 END) AS CorreoExiste
                                FROM Personal";

                    using (SqlCommand cmdVal = new SqlCommand(validar, con))
                    {
                        cmdVal.Parameters.AddWithValue("@doc", personal.CedulaCivil);
                        cmdVal.Parameters.AddWithValue("@correo", personal.Correo);

                        using (SqlDataReader rd = cmdVal.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                int docExiste = rd["DocExiste"] != DBNull.Value ? Convert.ToInt32(rd["DocExiste"]) : 0;
                                int correoExiste = rd["CorreoExiste"] != DBNull.Value ? Convert.ToInt32(rd["CorreoExiste"]) : 0;

                                if (docExiste > 0 && correoExiste > 0)
                                    return "Ya existen documento y correo.";

                                if (docExiste > 0)
                                    return "El documento ya está registrado.";

                                if (correoExiste > 0)
                                    return "El correo ya está registrado.";
                            }
                        }
                    }
                    string query = @"
                    INSERT INTO Personal (CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto, IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, FechaIngreso)
                    VALUES (@doc, @cedulaMilitar, @nom, @ape, @correo, @tel, @foto, @unidad, @tipo, @rango, @codigo, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@doc", personal.CedulaCivil);
                        cmd.Parameters.AddWithValue("@cedulaMilitar", personal.CedulaMilitar);
                        cmd.Parameters.AddWithValue("@nom", personal.Nombres);
                        cmd.Parameters.AddWithValue("@ape", personal.Apellidos);
                        cmd.Parameters.AddWithValue("@correo", personal.Correo);
                        cmd.Parameters.AddWithValue("@tel", personal.Telefono);
                        cmd.Parameters.AddWithValue("@foto", personal.Foto ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@unidad", personal.Unidad.Id);
                        cmd.Parameters.AddWithValue("@tipo", personal.TipoPersonal.Id);
                        cmd.Parameters.AddWithValue("@rango", (object)personal.Rango?.Id ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@codigo", Guid.NewGuid().ToString().Substring(0, 6));

                        cmd.ExecuteNonQuery();
                    }
                    return "OK";
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public ResultadoEXCL MtInsertarPersonalMasivo(List<Personal> lista)
        {
            using (SqlConnection con = ConexionDB.AbrirConexion())
            {
                con.Open();
                //SqlTransaction debido a que es un metodo que cuenta con varias consultas, y si una falla, se hace rollback de todo el proceso para mantener la integridad de los datos
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        int insertados = 0;
                        foreach (Personal person in lista)
                        {
                            string Checkquery = @"SELECT COUNT(*) FROM PERSONAL WHERE CedulaCivil = @doc OR Correo = @correo";
                            SqlCommand cmdCheck = new SqlCommand(Checkquery, con, tran);
                            cmdCheck.Parameters.AddWithValue("@doc", person.CedulaCivil);
                            cmdCheck.Parameters.AddWithValue("@correo", person.Correo);
                            int count = (int)cmdCheck.ExecuteScalar();
                            if (count > 0)
                            {
                                tran.Rollback();
                                return new ResultadoEXCL
                                {
                                    Exitoso = false,
                                    Mensaje = "Documento o correo electrónico duplicado",
                                    FilaError = person.NumeroFila,
                                    DocError = person.CedulaCivil,
                                    Insertados = insertados
                                };
                            }
                            string insertQuery = @"
                                    INSERT INTO Personal (CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto, IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, FechaIngreso)
                                    VALUES (@doc, @cedulaMilitar, @nom, @ape, @correo, @tel, @foto, @unidad, @tipo, @rango, @codigo, GETDATE())";
                            SqlCommand cmdInsert = new SqlCommand(insertQuery, con, tran);
                            cmdInsert.Parameters.AddWithValue("@doc", person.CedulaCivil);
                            cmdInsert.Parameters.AddWithValue("@cedulaMilitar", person.CedulaMilitar);
                            cmdInsert.Parameters.AddWithValue("@nom", person.Nombres);
                            cmdInsert.Parameters.AddWithValue("@ape", person.Apellidos);
                            cmdInsert.Parameters.AddWithValue("@correo", person.Correo);
                            cmdInsert.Parameters.AddWithValue("@tel", (object)person.Telefono ?? DBNull.Value);
                            cmdInsert.Parameters.AddWithValue("@foto", !string.IsNullOrEmpty(person.Foto) ? (object)person.Foto : "default.png");
                            cmdInsert.Parameters.AddWithValue("@unidad", person.Unidad.Id);
                            cmdInsert.Parameters.AddWithValue("@tipo", person.TipoPersonal.Id);
                            cmdInsert.Parameters.AddWithValue("@rango", (object)person.Rango?.Id ?? DBNull.Value);
                            cmdInsert.Parameters.AddWithValue("@codigo", string.IsNullOrWhiteSpace(person.CodigoAcceso) ? Guid.NewGuid().ToString().Substring(0, 6) : person.CodigoAcceso);
                            cmdInsert.ExecuteNonQuery();
                            insertados++;
                        }

                        tran.Commit();
                        return new ResultadoEXCL
                        {
                            Exitoso = true,
                            Mensaje = "Todos los registros insertados correctamente",
                            FilaError = 0,
                            DocError = null,
                            Insertados = insertados
                        };

                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        return new ResultadoEXCL
                        {
                            Exitoso = false,
                            Mensaje = "Error al insertar: " + ex.Message,
                        };
                    }
                }
            }
        }
    }
}