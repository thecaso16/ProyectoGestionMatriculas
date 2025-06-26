using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class aulaDAO : IAula
    {
        private readonly string cadena;

        public aulaDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Aula> GetAllAula()
        {
            List<Aula> aulas = new List<Aula>();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Aula_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    aulas.Add(new Aula()
                    {
                        IdAula = dr["IdAula"].ToString(),
                        Aforo = Convert.ToInt32(dr["Aforo"]),
                        Tipo = dr["Tipo"].ToString(),
                        Sede = new Sede()
                        {
                            Nombre = dr["Sede"].ToString()
                        },
                        Campus = new Campus()
                        {
                            Nombre = dr["Campus"].ToString()
                        }
                    });
                }
            }

            return aulas;
        }


        public Aula GetByIdAula(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Aula_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdAula", id);
            cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Aula()
                {
                    IdAula = dr["IdAula"].ToString(),
                    Aforo = Convert.ToInt32(dr["Aforo"]),
                    Tipo = dr["Tipo"].ToString(),


                    IdSede = dr["IdSede"].ToString(),
                    IdCampus = dr["IdCampus"].ToString(),


                    Sede = new Sede()
                    {
                        Nombre = dr["Sede"].ToString()
                    },
                    Campus = new Campus()
                    {
                        Nombre = dr["Campus"].ToString()
                    }
                };
            }

            return null;
        }



        public string InsertAula(Aula aula)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Aula_Insert", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAula", aula.IdAula);
                cmd.Parameters.AddWithValue("@IdSede", aula.Sede!.IdSede);
                cmd.Parameters.AddWithValue("@IdCampus", aula.Campus!.IdCampus);
                cmd.Parameters.AddWithValue("@Aforo", aula.Aforo);
                cmd.Parameters.AddWithValue("@Tipo", aula.Tipo);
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

        public string UpdateAula(Aula aula)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Aula_Update", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAula", aula.IdAula);
                cmd.Parameters.AddWithValue("@IdSede", aula.IdSede);
                cmd.Parameters.AddWithValue("@IdCampus", aula.IdCampus);

                cmd.Parameters.AddWithValue("@Aforo", aula.Aforo);
                cmd.Parameters.AddWithValue("@Tipo", aula.Tipo);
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
        public string DeleteAula(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Aula_Delete", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdAula", id);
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
