using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class cursoDAO : ICurso
    {
        private readonly string cadena;
        public cursoDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Curso> GetAllCurso()
        {
            List<Curso> cursos = new List<Curso>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Curso_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cursos.Add(new Curso()
                    {
                        IdCurso = dr["IdCurso"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        NumCreditos = Convert.ToInt32(dr["NumCreditos"]),
                        Carrera = new Carrera()
                        {
                            Nombre = dr["NombreCarrera"].ToString()
                        }
                    });
                }
                dr.Close();
            }
            return cursos;
        }

        public Curso GetByIdCurso(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Curso_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCurso", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Curso()
                {
                    IdCurso = dr["IdCurso"].ToString(),
                    Nombre = dr["Nombre"].ToString(),
                    Descripcion = dr["Descripcion"].ToString(),
                    NumCreditos = Convert.ToInt32(dr["NumCreditos"]),
                    Carrera = new Carrera()
                    {
                        Nombre = dr["NombreCarrera"].ToString()
                    }
                };
            }
            return null;
        }

        public string InsertCurso(Curso curso)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Curso_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", curso.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", curso.Descripcion);
                cmd.Parameters.AddWithValue("@NumCreditos", curso.NumCreditos);
                cmd.Parameters.AddWithValue("@IdCarrera", curso.Carrera!.IdCarrera);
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
        public string UpdateCurso(Curso curso)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Curso_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", curso.IdCurso);
                cmd.Parameters.AddWithValue("@Nombre", curso.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", curso.Descripcion);
                cmd.Parameters.AddWithValue("@NumCreditos", curso.NumCreditos);
                cmd.Parameters.AddWithValue("@IdCarrera", curso.Carrera!.IdCarrera);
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
        public string DeleteCurso(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Curso_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCurso", id);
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
