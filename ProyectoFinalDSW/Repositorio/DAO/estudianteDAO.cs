using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class estudianteDAO : IEstudiante
    {
        private readonly string cadena;
        public estudianteDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Estudiante> GetAllEstudiante()
        {
            List<Estudiante> estudiantes = new List<Estudiante>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Estudiante_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    estudiantes.Add(new Estudiante()
                    {
                        IdEstudiante = dr["IdEstudiante"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Apellido = dr["Apellido"].ToString(),
                        Dni = dr["Dni"].ToString(),
                        Email = dr["Email"].ToString(),
                        Celular = dr["Celular"].ToString(),
                        Direccion = dr["Direccion"].ToString(),
                        FechaNacimiento = dr["FechaNacimiento"].ToString(),
                        Ciclo = new Ciclo()
                        {
                            IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                        },
                        Usuario = new Usuario()
                        {
                            IdUsuario = dr["IdUsuario"].ToString(),
                        },
                        Carrera = new Carrera()
                        {
                            IdCarrera = dr["IdCarrera"].ToString(),
                            Nombre = dr["Nombre"].ToString()
                        }
                    });
                }
                dr.Close();
            }
            return estudiantes;
        }

        public Estudiante GetByIdEstudiante(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Estudiante_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdEstudiante", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Estudiante()
                {
                    IdEstudiante = dr["IdEstudiante"].ToString(),
                    Nombre = dr["Nombre"].ToString(),
                    Apellido = dr["Apellido"].ToString(),
                    Dni = dr["Dni"].ToString(),
                    Email = dr["Email"].ToString(),
                    Celular = dr["Celular"].ToString(),
                    Direccion = dr["Direccion"].ToString(),
                    FechaNacimiento = dr["FechaNacimiento"].ToString(),
                    Ciclo = new Ciclo()
                    {
                        IdCiclo = Convert.ToInt32(dr["IdCiclo"])
                    },
                    Usuario = new Usuario()
                    {
                        IdUsuario = dr["IdUsuario"].ToString(),
                    },
                    Carrera = new Carrera()
                    {
                        IdCarrera = dr["IdCarrera"].ToString(),
                        Nombre = dr["Nombre"].ToString()
                    }
                };

            }
            return null;
        }

        public string InsertEstudiante(Estudiante reg)
        {
            string respuesta = "";
            using (var con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Estudiante_Insert", con);
                cmd.Parameters.AddWithValue("@Nombre", reg.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", reg.Apellido);
                cmd.Parameters.AddWithValue("@Dni", reg.Dni);
                cmd.Parameters.AddWithValue("@Email", reg.Email);
                cmd.Parameters.AddWithValue("@Celular", reg.Celular);
                cmd.Parameters.AddWithValue("@Direccion", reg.Direccion);
                cmd.Parameters.AddWithValue("@FechaNacimiento", reg.FechaNacimiento);
                cmd.Parameters.AddWithValue("@IdCarrera", reg.Carrera!.IdCarrera);
                cmd.Parameters.AddWithValue("@IdCiclo", reg.Ciclo!.IdCiclo);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    con.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha agregado {i}";
                }
                catch (Exception ex)
                {
                    respuesta = ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
            return respuesta;
        }
        public string UpdateEstudiante(Estudiante estudiante)
        {
            string respuesta = "";
            using (var cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new("sp_Estudiante_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEstudiante", estudiante.IdEstudiante);
                cmd.Parameters.AddWithValue("@Nombre", estudiante.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", estudiante.Apellido);
                cmd.Parameters.AddWithValue("@Dni", estudiante.Dni);
                cmd.Parameters.AddWithValue("@Email", estudiante.Email);
                cmd.Parameters.AddWithValue("@Celular", estudiante.Celular);
                cmd.Parameters.AddWithValue("@Direccion", estudiante.Direccion);
                cmd.Parameters.AddWithValue("@FechaNacimiento", estudiante.FechaNacimiento);
                cmd.Parameters.AddWithValue("@IdCarrera", estudiante.Carrera!.IdCarrera);
                cmd.Parameters.AddWithValue("@IdCiclo", estudiante.Ciclo!.IdCiclo);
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
        public string DeleteEstudiante(string id)
        {
            string respuesta = "";
            using (var cn = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Estudiante_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdEstudiante", id);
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
