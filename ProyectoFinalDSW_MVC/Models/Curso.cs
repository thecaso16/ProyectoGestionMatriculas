using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Curso
    {
        [Key, StringLength(10)]
        public string? IdCurso { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Range(0, 5, ErrorMessage = "El número de créditos debe ser menor a 6.")]
        public int? NumCreditos { get; set; }

     
        public Carrera? Carrera { get; set; }

     
        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        public string? IdCarrera { get; set; }
    }
}
