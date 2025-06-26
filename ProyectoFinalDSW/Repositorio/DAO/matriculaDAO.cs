using Microsoft.Data.SqlClient;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.Interfaces;
using System.Data;

namespace ProyectoFinalDSW.Repositorio.DAO
{
    public class matriculaDAO : IMatricula
    {
        private readonly string cadena;

        public matriculaDAO()
        {
            cadena = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("sql");
        }

        public IEnumerable<Matricula> GetAllMatri()
        {
            var lista = new List<Matricula>();
            using var cn = new SqlConnection(cadena);
            using var cmd = new SqlCommand("sp_Matricula_GetAll", cn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var rawEstudiante = dr["Estudiante"].ToString() ?? "";
                lista.Add(new Matricula
                {
                    IdMatricula = dr["IdMatricula"].ToString(),
                   
                    IdEstudiante = ExtraerId(rawEstudiante),
                    
                    Estudiante = new Estudiante { Nombre = ExtraerNombre(rawEstudiante) },
                    FechaMatricula = dr["FechaMatricula"].ToString(),
                    IdCiclo = Convert.ToInt32(dr["Ciclo"]),
                    Ciclo = new Ciclo { IdCiclo = Convert.ToInt32(dr["Ciclo"]) }
                });
            }
            return lista;
        }

        public Matricula GetByIdMatri(string id)
        {
            using var cn = new SqlConnection(cadena);
            using var cmd = new SqlCommand("sp_Matricula_GetById", cn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdMatricula", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (!dr.Read()) return null;

            return new Matricula
            {
                IdMatricula = dr["IdMatricula"].ToString(),
                IdEstudiante = dr["IdEstudiante"].ToString(),
                Estudiante = new Estudiante { Nombre = dr["NombreEstudiante"].ToString() },
                FechaMatricula = dr["FechaMatricula"].ToString(),
                IdCiclo = Convert.ToInt32(dr["Ciclo"]),
                Ciclo = new Ciclo { IdCiclo = Convert.ToInt32(dr["Ciclo"]) }
            };
        }


        public string InsertMatri(Matricula matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula.IdEstudiante) || matricula.IdCiclo <= 0)
                return "Faltan datos: se requieren IdEstudiante e IdCiclo.";

            try
            {
                using var cn = new SqlConnection(cadena);
                using var cmd = new SqlCommand("sp_Matricula_Insert", cn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@IdEstudiante", matricula.IdEstudiante);
                cmd.Parameters.AddWithValue("@IdCiclo", matricula.IdCiclo);
                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                return $"Se ha registrado correctamente ({filas})";
            }
            catch (Exception ex)
            {
                return $"Error al insertar matrícula: {ex.Message}";
            }
        }

        public string UpdateMatri(Matricula matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula.IdMatricula))
                return "Falta el IdMatricula.";

            try
            {
                using var cn = new SqlConnection(cadena);
                using var cmd = new SqlCommand("sp_Matricula_Update", cn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@IdMatricula", matricula.IdMatricula);
                cmd.Parameters.AddWithValue("@IdEstudiante", matricula.IdEstudiante);
                cmd.Parameters.AddWithValue("@IdCiclo", matricula.IdCiclo);
                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                return $"Se ha actualizado correctamente ({filas})";
            }
            catch (Exception ex)
            {
                return $"Error al actualizar matrícula: {ex.Message}";
            }
        }

        public string DeleteMatri(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return "Falta el IdMatricula.";

            try
            {
                using var cn = new SqlConnection(cadena);
                using var cmd = new SqlCommand("sp_Matricula_Delete", cn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@IdMatricula", id);
                cn.Open();
                int filas = cmd.ExecuteNonQuery();
                return $"Se ha eliminado correctamente ({filas})";
            }
            catch (Exception ex)
            {
                return $"Error al eliminar matrícula: {ex.Message}";
            }
        }

        
        private string ExtraerId(string raw)
        {
            return raw.Split('-')[0].Trim();
        }


       
        private string ExtraerNombre(string raw)
        {
            var idx = raw.IndexOf('-');
            return idx >= 0 ? raw.Substring(idx + 1).Trim() : raw.Trim();
        }
    }
}
