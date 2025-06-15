using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW.Models
{
    public class Matricula
    {
        [Key]
        [StringLength(20)]
        public string? IdMatricula { get; set; }
        public Estudiante? Estudiante { get; set; }

        public string? FechaMatricula { get; set; }

        public Ciclo? Ciclo { get; set; }
    }
}
