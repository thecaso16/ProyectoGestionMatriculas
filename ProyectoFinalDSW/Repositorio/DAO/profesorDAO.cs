using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class profesorDAO : IProfesor
    {
        private readonly string cadena;
        public profesorDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Profesor> GetAllProfesor()
        {
            List<Profesor> lista = new List<Profesor>();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_Profesor_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Profesor
                    {
                        IdProfesor = reader["IdProfesor"].ToString(),
                        Nombre = reader["Nombre"].ToString(),
                        Apellido = reader["Apellido"].ToString(),
                        Dni = reader["Dni"].ToString(),
                        Email = reader["Email"].ToString(),
                        Celular = reader["Celular"].ToString(),
                        Direccion = reader["Direccion"].ToString(),
                        FechaContratacion = reader["FechaContratacion"].ToString(),
                        Usuario = new Usuario
                        {
                            IdUsuario = reader["IdUsuario"].ToString(),
                            Correo = reader["Correo"].ToString(),
                        }
                    });
                }
                reader.Close();
            }
            return lista;
        }

        public Profesor GetByIdProfesor(string id)
        {
            Profesor profesor = null;
            using SqlConnection con = new SqlConnection(cadena);
            using SqlCommand cmd = new SqlCommand("sp_Profesor_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdProfesor", id);
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                profesor = new Profesor
                {
                    IdProfesor = reader["IdProfesor"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Apellido = reader["Apellido"].ToString(),
                    Dni = reader["Dni"].ToString(),
                    Email = reader["Email"].ToString(),
                    Celular = reader["Celular"].ToString(),
                    Direccion = reader["Direccion"].ToString(),
                    FechaContratacion = reader["FechaContratacion"].ToString(),
                    Usuario = new Usuario
                    {
                        IdUsuario = reader["IdUsuario"].ToString(),
                        Correo = reader["Correo"].ToString()
                    }
                };
            }
            return profesor;
        }

        public string InsertProfesor(Profesor profesor)
        {
            string respuesta = "";

            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Profesor_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", profesor.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", profesor.Apellido);
                cmd.Parameters.AddWithValue("@Dni", profesor.Dni);
                cmd.Parameters.AddWithValue("@Email", profesor.Email);
                cmd.Parameters.AddWithValue("@Celular", profesor.Celular);
                cmd.Parameters.AddWithValue("@Direccion", profesor.Direccion);
                cmd.Parameters.AddWithValue("@FechaContratacion", profesor.FechaContratacion);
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

        public string UpdateProfesor(Profesor profesor)
        {
            string respuesta = "";
            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Profesor_Update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProfesor", profesor.IdProfesor);
                cmd.Parameters.AddWithValue("@Nombre", profesor.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", profesor.Apellido);
                cmd.Parameters.AddWithValue("@Dni", profesor.Dni);
                cmd.Parameters.AddWithValue("@Email", profesor.Email);
                cmd.Parameters.AddWithValue("@Celular", profesor.Celular);
                cmd.Parameters.AddWithValue("@Direccion", profesor.Direccion);
                cmd.Parameters.AddWithValue("@FechaContratacion", profesor.FechaContratacion);
                try
                {
                    con.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha actualizado {i}";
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

        public string DeleteProfesor(string id)
        {
            string respuesta = "";
            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Profesor_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProfesor", id);
                try
                {
                    con.Open();
                    int i = cmd.ExecuteNonQuery();
                    respuesta = $"Se ha eliminado {i}";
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
    }
}
