using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class detallematriculaDAO : IDetalleMatricula
    {
        private readonly string cadena;
        public detallematriculaDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }
        public IEnumerable<DetalleMatricula> GetAllDet()
        {
            List<DetalleMatricula> detalleMatriculas = new List<DetalleMatricula>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_DetalleMatricula_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    detalleMatriculas.Add(new DetalleMatricula
                    {
                        Matricula = new Matricula
                        {
                            IdMatricula = dr["IdMatricula"].ToString()
                        },
                        IdDetalle = dr["IdDetalle"].ToString(),
                        Asignacion = new Asignacion
                        {
                            IdAsignacion = dr["IdAsignacion"].ToString(),
                            Aula = new Aula
                            {
                                Campus = new Campus
                                {
                                    IdCampus = dr["IdCampus"].ToString(),
                                },
                                IdAula = dr["IdAula"].ToString(),
                                Sede = new Sede
                                {
                                    Nombre = dr["NombreSede"].ToString(),
                                },

                            },
                            Horario = dr["Horario"].ToString(),
                            Curso = new Curso
                            {
                                Nombre = dr["Nombre"].ToString(),
                                NumCreditos = Convert.ToInt32(dr["NumCreditos"]),
                            },
                        },
                        FechaInscripcion = dr["FechaInscripcion"].ToString(),
                        FechaRetiro = dr["FechaRetiro"].ToString(),
                        Estado = dr["Estado"].ToString()
                    });
                }
                dr.Close();
            }
            return detalleMatriculas;
        }
        public DetalleMatricula GetByIdDet(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_DetalleMatricula_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdDetalle", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new DetalleMatricula()
                {
                    Matricula = new Matricula
                    {
                        IdMatricula = dr["IdMatricula"].ToString()
                    },
                    IdDetalle = dr["IdDetalle"].ToString(),
                    Asignacion = new Asignacion
                    {
                        IdAsignacion = dr["IdAsignacion"].ToString(),
                        Aula = new Aula
                        {
                            Campus = new Campus
                            {
                                IdCampus = dr["IdCampus"].ToString(),
                            },
                            IdAula = dr["IdAula"].ToString(),
                            Sede = new Sede
                            {
                                Nombre = dr["NombreSede"].ToString(),
                            },

                        },
                        Horario = dr["Horario"].ToString(),
                        Curso = new Curso
                        {
                            Nombre = dr["Nombre"].ToString(),
                            NumCreditos = Convert.ToInt32(dr["NumCreditos"]),
                        },
                    },
                    FechaInscripcion = dr["FechaInscripcion"].ToString(),
                    FechaRetiro = dr["FechaRetiro"].ToString(),
                    Estado = dr["Estado"].ToString()
                };
            }
            return null;
        }
        public string InsertDet(DetalleMatricula detalleMatricula)
        {
            string respuesta = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_DetalleMatricula_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdMatricula", detalleMatricula.Matricula!.IdMatricula);
                cmd.Parameters.AddWithValue("@IdAsignacion", detalleMatricula.Asignacion!.IdAsignacion);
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
        public string UpdateDet(DetalleMatricula detalleMatricula)
        {
            string respuesta = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_DetalleMatricula_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdDetalle", detalleMatricula.IdDetalle);
                cmd.Parameters.AddWithValue("@IdMatricula", detalleMatricula.Matricula!.IdMatricula);
                cmd.Parameters.AddWithValue("@IdAsignacion", detalleMatricula.Asignacion!.IdAsignacion);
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
        public string DeleteDet(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_DetalleMatricula_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdDetalle", id);
                try
                {
                    cn.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha retirado {i}";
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
