using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class matriculaDAO : IMatricula
    {
        private readonly string cadena;
        public matriculaDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }
        public IEnumerable<Matricula> GetAllMatri()
        {
            List<Matricula> matriculas = new List<Matricula>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Matricula_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    matriculas.Add(new Matricula
                    {
                        IdMatricula = dr["IdMatricula"].ToString(),
                        Estudiante = new Estudiante
                        {
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            Usuario = new Usuario
                            {
                                IdUsuario = dr["IdUsuario"].ToString()
                            }
                        },
                        FechaMatricula = dr["FechaMatricula"].ToString(),
                        Ciclo = new Ciclo
                        {
                            IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                        }
                    });
                }
                dr.Close();
            }
            return matriculas;
        }
        public Matricula GetByIdMatri(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Matricula_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdMatricula", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Matricula()
                {
                    IdMatricula = dr["IdMatricula"].ToString(),
                    Estudiante = new Estudiante
                    {
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Usuario = new Usuario
                        {
                            IdUsuario = dr["IdUsuario"].ToString()
                        }
                    },
                    FechaMatricula = dr["FechaMatricula"].ToString(),
                    Ciclo = new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                    }
                };
            }
            return null;
        }
        public string InsertMatri(Matricula matricula)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Matricula_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEstudiante", matricula.Estudiante!.IdEstudiante);
                cmd.Parameters.AddWithValue("@IdCiclo", matricula.Ciclo!.IdCiclo);
                try
                {
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha agregado {i}";
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
                }
                finally
                {
                    cn.Close();
                }
            }
            return respuesta;
        }
        public string UpdateMatri(Matricula matricula)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Matricula_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMatricula", matricula.IdMatricula);
                cmd.Parameters.AddWithValue("@IdEstudiante", matricula.Estudiante!.IdEstudiante);
                cmd.Parameters.AddWithValue("@IdCiclo", matricula.Ciclo!.IdCiclo);
                try
                {
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha actualizado {i}";
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
                }
                finally
                {
                    cn.Close();
                }
            }
            return respuesta;
        }
        public string DeleteMatri(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Matricula_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMatricula", id);
                try
                {
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha eliminado {i}";
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
                }
                finally
                {
                    cn.Close();
                }
            }
            return respuesta;
        }
    }
}
