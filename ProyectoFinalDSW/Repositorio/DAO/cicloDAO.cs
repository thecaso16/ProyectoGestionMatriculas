using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class cicloDAO : ICiclo
    {
        private readonly string cadena;
        public cicloDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Ciclo> GetAllCiclo()
        {
            List<Ciclo> ciclos = new List<Ciclo>();
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Ciclo_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ciclos.Add(new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(dr["IdCiclo"]),
                        NumCiclo = dr["NumCiclo"].ToString()
                    });
                }
                dr.Close();
            }
            return ciclos;
        }

        public Ciclo GetByIdCiclo(int id)
        {
            Ciclo ciclo = null;
            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("sp_Ciclo_GetById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdCiclo", id);
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ciclo = new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(reader["IdCiclo"]),
                        NumCiclo = reader["NumCiclo"].ToString()
                    };
                }
            }
            return ciclo;
        }

        public string InsertCiclo(Ciclo ciclo)
        {
            string respuesta = "";
            using (var con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new("sp_Ciclo_Insert", con);
                cmd.Parameters.AddWithValue("@NumCiclo", ciclo.NumCiclo);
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
        public string UpdateCiclo(Ciclo ciclo)
        {
            string respuesta = "";
            using (var con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Ciclo_Update", con);
                cmd.Parameters.AddWithValue("@IdCiclo", ciclo.IdCiclo);
                cmd.Parameters.AddWithValue("@NumCiclo", ciclo.NumCiclo);
                cmd.CommandType = CommandType.StoredProcedure;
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

        public string DeleteCiclo(int id)
        {
            string respuesta = "";
            using (var con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Ciclo_Delete", con);
                cmd.Parameters.AddWithValue("@IdCiclo", id);
                cmd.CommandType = CommandType.StoredProcedure;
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
