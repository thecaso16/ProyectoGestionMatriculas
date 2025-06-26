using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Asignacion
    {
        [Key, StringLength(10)]
        public string? IdAsignacion { get; set; }


        [Required, StringLength(10)]
        public string? IdCurso { get; set; }
        public Curso? Curso { get; set; }


        [Required, StringLength(5)]
        public string? IdProfesor { get; set; }
        public Profesor? Profesor { get; set; }


        [Required, StringLength(3)]
        public string? IdAula { get; set; }
        public Aula? Aula { get; set; }

        [Required]
        public int IdCiclo { get; set; }
        public Ciclo? Ciclo { get; set; }

        [Required, StringLength(100)]
        public string? Horario { get; set; }


        [Required, StringLength(5)]
        public string? IdCarrera { get; set; }
        public Carrera? Carrera { get; set; }
    }
}
