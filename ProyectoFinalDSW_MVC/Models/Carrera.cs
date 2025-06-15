using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Carrera
    {
        [Key]
        [StringLength(5)]
        public string? IdCarrera { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(200)]
        public string? Descripcion { get; set; }
    }
}
