using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class usuarioDAO : IUsuario
    {
        private readonly string cadena;

        public usuarioDAO()
        {
            cadena = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetConnectionString("sql");
        }

        public Usuario ValidarUsuario(string usuario, string contrasena)
        {
            Usuario user = null;
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_LoginUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    user = new Usuario
                    {
                        IdUsuario = dr.GetString(0),
                        Correo = dr.GetString(1),
                        Contrasena = dr.GetString(2),
                        TipoUsuario = dr.GetString(3)
                    };
                }
                dr.Close();
            }
            return user;
        }

        public IEnumerable<Usuario> GetAllUsuario()
        {
            List<Usuario> usuarios = new List<Usuario>();
            using (SqlConnection cn = new(cadena))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("sp_Usuario_GetAll", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    usuarios.Add(new Usuario
                    {
                        IdUsuario = dr["IdUsuario"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Contrasena = dr["Contrasena"].ToString(),
                        TipoUsuario = dr["TipoUsuario"].ToString()
                    });
                }
                dr.Close();
            }
            return usuarios;
        }

        public Usuario GetByIdUsuario(string id)
        {
            using SqlConnection cn = new(cadena);
            SqlCommand cmd = new("sp_Usuario_GetById", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdUsuario", id);
            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new Usuario
                {
                    IdUsuario = dr["IdUsuario"].ToString(),
                    Correo = dr["Correo"].ToString(),
                    Contrasena = dr["Contrasena"].ToString(),
                    TipoUsuario = dr["TipoUsuario"].ToString()
                };
            }
            return null;
        }

        public string InsertUsuario(Usuario usuario)
        {
            string respuesta = "";

            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Usuario_Insert", cn);
                cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena);
                cmd.Parameters.AddWithValue("@TipoUsuario", usuario.TipoUsuario);
                cmd.CommandType = CommandType.StoredProcedure;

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

        public string UpdateUsuario(Usuario usuario)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Usuario_Update", cn);
                cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena);
                cmd.Parameters.AddWithValue("@TipoUsuario", usuario.TipoUsuario);
                cmd.CommandType = CommandType.StoredProcedure;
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

        public string DeleteUsuario(string id)
        {
            string respuesta = "";
            using (SqlConnection cn = new(cadena))
            {
                SqlCommand cmd = new("sp_Usuario_Delete", cn);
                cmd.Parameters.AddWithValue("@IdUsuario", id);
                cmd.CommandType = CommandType.StoredProcedure;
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
