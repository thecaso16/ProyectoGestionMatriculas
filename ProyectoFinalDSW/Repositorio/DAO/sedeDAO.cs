using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class sedeDAO : ISede
    {
        private readonly string cadena;
        public sedeDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Sede> GetAllSede()
        {
            List<Sede> lista = new List<Sede>();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_Sede_GetAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Sede
                    {
                        IdSede = reader["IdSede"].ToString(),
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }
            return lista;
        }

        public Sede GetByIdSede(int id)
        {
            Sede sede = null;
            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("sp_Sede_GetById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdSede", id);
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    sede = new Sede
                    {
                        IdSede = reader["IdSede"].ToString(),
                        Nombre = reader["Nombre"].ToString()
                    };
                }
            }
            return sede;
        }

        public string InsertSede(Sede sede)
        {
            string respuesta = "";
            using (SqlConnection con = new SqlConnection(cadena))
            {
                using SqlCommand cmd = new SqlCommand("sp_Sede_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", sede.Nombre);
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
        ////Uncomment the following methods if you want to implement update and delete functionality
        //public string UpdateSede(Sede sede)
        //{
        //    string respuesta = "";
        //    using (SqlConnection con = new SqlConnection(cadena))
        //    {
        //        SqlCommand cmd = new SqlCommand("sp_Sede_Update", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@IdSede", sede.IdSede);
        //        cmd.Parameters.AddWithValue("@Nombre", sede.Nombre);
        //        try
        //        {
        //            con.Open();
        //            int i = cmd.ExecuteNonQuery();
        //            respuesta = $"Se ha actualizado {i}";
        //        }
        //        catch (Exception ex)
        //        {
        //            respuesta = ex.Message;
        //        }
        //        finally
        //        {
        //            con.Close();
        //        }
        //    }
        //    return respuesta;
        //}

        //public string DeleteSede(int id)
        //{
        //    string respuesta = "";
        //    using (SqlConnection con = new SqlConnection(cadena))
        //    {
        //        using SqlCommand cmd = new SqlCommand("sp_Sede_Delete", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@IdSede", id);
        //        try
        //        {
        //            con.Open();
        //            int i = cmd.ExecuteNonQuery();
        //            respuesta = $"Se ha agregado {i}";
        //        }
        //        catch (Exception ex)
        //        {
        //            respuesta = ex.Message;
        //        }
        //        finally
        //        {
        //            con.Close();
        //        }
        //    }
        //    return respuesta;
        //}
    }
}
