using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class campusDAO : ICampus
    {
        private readonly string cadena;

        public campusDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Campus> GetAllCampus()
        {
            List<Campus> camp = new List<Campus>();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Campus_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    camp.Add(new Campus()
                    {
                        IdCampus = dr["IdCampus"].ToString(),
                        Nombre = dr["Campus"].ToString(),
                        IdSede = dr["IdSede"].ToString(),
                        Sede = new Sede()
                        {
                            IdSede = dr["IdSede"].ToString(),
                            Nombre = dr["Sede"].ToString()
                        }
                    });
                }
                dr.Close();
            }

            return camp;
        }


        public Campus GetByIdCampus(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Campus_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdCampus", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Campus()
                {
                    IdCampus = dr["IdCampus"].ToString(),
                    Nombre = dr["Campus"].ToString(),
                    IdSede = dr["IdSede"].ToString(),
                    Sede = new Sede()
                    {
                        IdSede = dr["IdSede"].ToString(),
                        Nombre = dr["Sede"].ToString()
                    }
                };
            }
            return null;
        }


        public string InsertCampus(Campus campus)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Campus_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", campus.Nombre);
                cmd.Parameters.AddWithValue("@IdSede", campus.IdSede);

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

        public string UpdateCampus(Campus campus)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Campus_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCampus", campus.IdCampus);
                cmd.Parameters.AddWithValue("@Nombre", campus.Nombre);
                cmd.Parameters.AddWithValue("@IdSede", campus.IdSede);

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



        public string DeleteCampus(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                using SqlCommand cmd = new("sp_Campus_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCampus", id);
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
