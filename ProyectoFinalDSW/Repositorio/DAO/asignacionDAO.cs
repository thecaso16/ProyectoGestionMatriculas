using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class asignacionDAO : IAsignacion
    {
        private readonly string cadena;
        public asignacionDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Asignacion> GetAllAsignacion()
        {
            List<Asignacion> cursos = new List<Asignacion>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignacion_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cursos.Add(new Asignacion()
                    {
                        IdAsignacion = dr["IdAsignacion"].ToString(),
                        Curso = new Curso
                        {
                            IdCurso = dr["IdCurso"].ToString(),
                            Nombre = dr["Nombre"].ToString()
                        },
                        Profesor = new Profesor
                        {
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString()
                        },
                        Aula = new Aula
                        {
                            IdAula = dr["IdAula"].ToString(),
                            Campus = new Campus
                            {
                                IdCampus = dr["IdCampus"].ToString()
                            },
                            Sede = new Sede
                            {
                                Nombre = dr["Nombre"].ToString()
                            }
                        },
                        Ciclo = new Ciclo
                        {
                            IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                        },
                        Horario = dr["Horario"].ToString(),
                        Carrera = new Carrera
                        {
                            Nombre = dr["Nombre"].ToString()
                        }
                    });
                }
                dr.Close();
            }
            return cursos;
        }

        public Asignacion GetByIdAsignacion(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Asignacion_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdAsignacion", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Asignacion()
                {
                    IdAsignacion = dr["IdAsignacion"].ToString(),
                    Curso = new Curso
                    {
                        IdCurso = dr["IdCurso"].ToString(),
                        Nombre = dr["Nombre"].ToString()
                    },
                    Profesor = new Profesor
                    {
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString()
                    },
                    Aula = new Aula
                    {
                        IdAula = dr["IdAula"].ToString(),
                        Campus = new Campus
                        {
                            IdCampus = dr["IdCampus"].ToString()
                        },
                        Sede = new Sede
                        {
                            Nombre = dr["Nombre"].ToString()
                        }
                    },
                    Ciclo = new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                    },
                    Horario = dr["Horario"].ToString(),
                    Carrera = new Carrera
                    {
                        Nombre = dr["Nombre"].ToString()
                    }
                };
            }
            return null;
        }

        public string InsertAsignacion(Asignacion curso)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Asignacion_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", curso.IdAsignacion);
                cmd.Parameters.AddWithValue("@IdCurso", curso.Curso!.IdCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", curso.Profesor!.IdProfesor);
                cmd.Parameters.AddWithValue("@IdAula", curso.Aula!.IdAula);
                cmd.Parameters.AddWithValue("@IdCiclo", curso.Ciclo!.IdCiclo);
                cmd.Parameters.AddWithValue("@Horario", curso.Horario);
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

        public string UpdateAsignacion(Asignacion curso)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Asignacion_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", curso.IdAsignacion);
                cmd.Parameters.AddWithValue("@IdCurso", curso.Curso!.IdCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", curso.Profesor!.IdProfesor);
                cmd.Parameters.AddWithValue("@IdAula", curso.Aula!.IdAula);
                cmd.Parameters.AddWithValue("@IdCiclo", curso.Ciclo!.IdCiclo);
                cmd.Parameters.AddWithValue("@Horario", curso.Horario);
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
        public string DeleteAsignacion(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Asignacion_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAsignacion", id);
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
