using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW.Models
{
    public class DetalleMatricula
    {
        [Key]
        [StringLength(30)]
        public string? IdDetalle { get; set; }

      
        [Required]
        [StringLength(20)]
        public string? IdMatricula { get; set; }

        [Required]
        [StringLength(10)]
        public string? IdAsignacion { get; set; }

        [StringLength(20)]
        public string? Estado { get; set; }

        [StringLength(20)]
        public string? FechaInscripcion { get; set; }

        [StringLength(20)]
        public string? FechaRetiro { get; set; }

      
        public Matricula? Matricula { get; set; }
        public Asignacion? Asignacion { get; set; }
    }
}
