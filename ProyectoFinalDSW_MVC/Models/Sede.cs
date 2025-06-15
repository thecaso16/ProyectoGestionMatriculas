using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Sede
    {
        [Key]
        [StringLength(2)]
        public string? IdSede { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }
    }
}
