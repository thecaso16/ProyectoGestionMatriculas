using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW.Models
{
    public class Matricula
    {
        [Key, StringLength(20)]
        public string? IdMatricula { get; set; }


        [Required, StringLength(5)]
        public string? IdEstudiante { get; set; }

        [Required]
        public int IdCiclo { get; set; }

        public Estudiante? Estudiante { get; set; }

        [Required]
        public String FechaMatricula { get; set; }

        public Ciclo? Ciclo { get; set; }
    }
}
