using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProyectoFinalDSW_MVC.Models; 
namespace ProyectoFinalDSW_MVC.Models
{
    public class DetalleMatricula
    {
        [Key, StringLength(30)]
        public string? IdDetalle { get; set; }

 
        [Required, StringLength(20)]
        public string? IdMatricula { get; set; }

        [ForeignKey(nameof(IdMatricula))]
        public Matricula? Matricula { get; set; }

    
        [Required, StringLength(10)]
        public string? IdAsignacion { get; set; }

        [ForeignKey(nameof(IdAsignacion))]
        public Asignacion? Asignacion { get; set; }

        [Required, StringLength(20)]
        public string? Estado { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        [DataType(DataType.Date)]
        public DateTime? FechaInscripcion { get; set; }

        [Display(Name = "Fecha de Retiro")]
        [DataType(DataType.Date)]
        public DateTime? FechaRetiro { get; set; }
    }
}
