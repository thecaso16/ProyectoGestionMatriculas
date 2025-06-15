using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class carreraDAO : ICarrera
    {
        private readonly string cadena;
        public carreraDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }
        public IEnumerable<Carrera> GetAllCarr()
        {
            List<Carrera> carreras = new List<Carrera>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Carrera_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    carreras.Add(new Carrera
                    {
                        IdCarrera = dr["IdCarrera"].ToString(),
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString()
                    });
                }
                dr.Close();
            }
            return carreras;
        }
        public Carrera GetByIdCarr(string id)
        {
            Carrera carrera = null;
            using SqlConnection con = new SqlConnection(cadena);
            using SqlCommand cmd = new SqlCommand("sp_Carrera_GetById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCarrera", id);
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                carrera = new Carrera
                {
                    IdCarrera = reader["IdCarrera"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Descripcion = reader["Descripcion"].ToString()
                };
            }
            return carrera;
        }

        public string InsertCarr(Carrera carrera)
        {
            string respuesta = "";
            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Carrera_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCarrera", carrera.IdCarrera);
                cmd.Parameters.AddWithValue("@Nombre", carrera.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", carrera.Descripcion);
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
        public string UpdateCarr(Carrera carrera)
        {
            string respuesta = "";
            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Carrera_Update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCarrera", carrera.IdCarrera);
                cmd.Parameters.AddWithValue("@Nombre", carrera.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", carrera.Descripcion);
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

        public string DeleteCarr(string id)
        {
            string respuesta = "";

            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Carrera_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCarrera", id);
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