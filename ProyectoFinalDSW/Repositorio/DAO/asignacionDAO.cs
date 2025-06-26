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
            List<Asignacion> asignaciones = new List<Asignacion>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignacion_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    asignaciones.Add(new Asignacion()
                    {
                        IdAsignacion = dr["IdAsignacion"].ToString(),
                        Curso = new Curso
                        {
                            IdCurso = dr["IdCurso"].ToString(),
                            Nombre = dr["NombreCurso"].ToString()
                        },
                        Profesor = new Profesor
                        {
                            IdProfesor = dr["IdProfesor"].ToString(),
                            Nombre = dr["NombreProfesor"].ToString(),
                            Apellido = dr["ApellidoProfesor"].ToString()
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
                                IdSede = dr["IdSede"].ToString(),
                                Nombre = dr["NombreSede"].ToString()
                            }
                        },
                        Ciclo = new Ciclo
                        {
                            IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                        },
                        Horario = dr["Horario"].ToString(),
                        Carrera = new Carrera
                        {
                            IdCarrera = dr["IdCarrera"].ToString(),
                            Nombre = dr["NombreCarrera"].ToString()
                        }
                    });
                }
            }
            return asignaciones;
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
                        Nombre = dr["NombreCurso"].ToString()
                    },
                    Profesor = new Profesor
                    {
                        IdProfesor = dr["IdProfesor"].ToString(),
                        Nombre = dr["NombreProfesor"].ToString(),
                        Apellido = dr["ApellidoProfesor"].ToString()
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
                            IdSede = dr["IdSede"].ToString(),
                            Nombre = dr["NombreSede"].ToString()
                        }
                    },
                    Ciclo = new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                    },
                    Horario = dr["Horario"].ToString(),
                    Carrera = new Carrera
                    {
                        IdCarrera = dr["IdCarrera"].ToString(),
                        Nombre = dr["NombreCarrera"].ToString()
                    }
                };
            }
            return null;
        }

        public string InsertAsignacion(Asignacion curso)
        {
            string respuesta = "";

            if (curso.Curso == null || curso.Profesor == null || curso.Aula == null || curso.Ciclo == null || curso.Carrera == null)
                return "Faltan datos: algún objeto relacionado es null";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Asignacion_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdCurso", curso.Curso.IdCurso);
                cmd.Parameters.AddWithValue("@IdProfesor", curso.Profesor.IdProfesor);
                cmd.Parameters.AddWithValue("@IdAula", curso.Aula.IdAula);
                cmd.Parameters.AddWithValue("@IdCiclo", curso.Ciclo.IdCiclo);
                cmd.Parameters.AddWithValue("@Horario", curso.Horario);
                cmd.Parameters.AddWithValue("@IdCarrera", curso.Carrera.IdCarrera);

                try
                {
                    cn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                
                        respuesta = "Asignación creada con ID: " + dr["IdAsignacion"].ToString();
                    }
                    else
                    {
                        respuesta = "No se pudo insertar la asignación.";
                    }
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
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
                    if (i > 0)
                        respuesta = "Asignación actualizada correctamente";
                    else
                        respuesta = "No se actualizó ninguna fila. Verifique el ID.";
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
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
            }
            return respuesta;
        }
    }
}
