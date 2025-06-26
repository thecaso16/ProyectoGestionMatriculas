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
            List<DetalleMatricula> detalleMatriculas = new();

            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_DetalleMatricula_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    detalleMatriculas.Add(new DetalleMatricula
                    {
                        IdDetalle = dr["IdDetalle"].ToString(),
                        Estado = dr["Estado"].ToString(),
                        FechaInscripcion = Convert.ToDateTime(dr["FechaInscripcion"]).ToString("yyyy-MM-dd"),
                        FechaRetiro = dr["FechaRetiro"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaRetiro"]).ToString("yyyy-MM-dd"),

                        Matricula = new Matricula
                        {
                            IdMatricula = dr["IdMatricula"].ToString()
                        },

                        Asignacion = new Asignacion
                        {
                            IdAsignacion = dr["IdAsignacion"].ToString(),
                            Horario = dr["Horario"].ToString(),

                            Curso = new Curso
                            {
                                Nombre = dr["NombreCurso"].ToString(),
                                NumCreditos = Convert.ToInt32(dr["NumCreditos"])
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
                                    Nombre = dr["NombreSede"].ToString()
                                }
                            }
                        }
                    });
                }

                dr.Close();
            }

            return detalleMatriculas;
        }

        public DetalleMatricula? GetByIdDet(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_DetalleMatricula_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdDetalle", id);
            cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new DetalleMatricula
                {
                    IdDetalle = dr["IdDetalle"].ToString(),
                    Estado = dr["Estado"].ToString(),
                    FechaInscripcion = Convert.ToDateTime(dr["FechaInscripcion"]).ToString("yyyy-MM-dd"),
                    FechaRetiro = dr["FechaRetiro"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaRetiro"]).ToString("yyyy-MM-dd"),


                    IdMatricula = dr["IdMatricula"].ToString(),
                    IdAsignacion = dr["IdAsignacion"].ToString(),

                    Matricula = new Matricula
                    {
                        IdMatricula = dr["IdMatricula"].ToString()
                    },

                    Asignacion = new Asignacion
                    {
                        IdAsignacion = dr["IdAsignacion"].ToString(),
                        Horario = dr["Horario"].ToString(),

                        Curso = new Curso
                        {
                            Nombre = dr["NombreCurso"].ToString(),
                            NumCreditos = Convert.ToInt32(dr["NumCreditos"])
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
                                Nombre = dr["NombreSede"].ToString()
                            }
                        }
                    }
                };

            }

            return null;
        }

        public string InsertDet(DetalleMatricula detalleMatricula)
        {
            string respuesta;

            using SqlConnection cn = new(cadena);
            using SqlCommand cmd = new("sp_DetalleMatricula_Insert", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdMatricula", detalleMatricula.IdMatricula);
            cmd.Parameters.AddWithValue("@IdAsignacion", detalleMatricula.IdAsignacion);


            try
            {
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                respuesta = $"Se ha agregado {i} registro(s).";
            }
            catch (Exception ex)
            {
                respuesta = "Error: " + ex.Message;
            }

            return respuesta;
        }

        public string UpdateDet(DetalleMatricula detalleMatricula)
        {
            string respuesta;

            using SqlConnection cn = new(cadena);
            using SqlCommand cmd = new("sp_DetalleMatricula_Update", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdDetalle", detalleMatricula.IdDetalle);
            cmd.Parameters.AddWithValue("@IdMatricula", detalleMatricula.IdMatricula);
            cmd.Parameters.AddWithValue("@IdAsignacion", detalleMatricula.IdAsignacion);

            try
            {
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                respuesta = $"Se ha actualizado {i} registro(s).";
            }
            catch (Exception ex)
            {
                respuesta = "Error: " + ex.Message;
            }

            return respuesta;
        }


        public string DeleteDet(string id)
        {
            string respuesta;

            using SqlConnection cn = new(cadena);
            using SqlCommand cmd = new("sp_DetalleMatricula_Delete", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdDetalle", id);

            try
            {
                cn.Open();
                int i = cmd.ExecuteNonQuery();
                respuesta = $"Se ha retirado {i} registro(s).";
            }
            catch (Exception ex)
            {
                respuesta = "Error: " + ex.Message;
            }

            return respuesta;
        }
    }
}
