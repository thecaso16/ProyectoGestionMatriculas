using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Asignacion
    {
        [Key, StringLength(10)]
        public string? IdAsignacion { get; set; }

        public Curso? Curso { get; set; }

        public Profesor? Profesor { get; set; }

        public Aula? Aula { get; set; }

        public Ciclo? Ciclo { get; set; }

        [StringLength(100)]
        public string? Horario { get; set; }
        public Carrera? Carrera { get; set; }
    }
}
