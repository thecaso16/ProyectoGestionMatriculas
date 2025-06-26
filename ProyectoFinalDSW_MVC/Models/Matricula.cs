using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Matricula
    {
        [Key, StringLength(20)]
        public string? IdMatricula { get; set; }

        
        [Required, StringLength(5)]
        public string? IdEstudiante { get; set; }

        [ForeignKey(nameof(IdEstudiante))]
        public Estudiante? Estudiante { get; set; }

  
        [Required]
        [DataType(DataType.Date)]
        public String FechaMatricula { get; set; }

    
        [Required]
        public int IdCiclo { get; set; }

        [ForeignKey(nameof(IdCiclo))]
        public Ciclo? Ciclo { get; set; }
    }
}
