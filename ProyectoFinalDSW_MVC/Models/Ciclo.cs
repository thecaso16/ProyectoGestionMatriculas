using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Ciclo
    {
        [Key]
        public int? IdCiclo { get; set; }

        [StringLength(20)]
        public string? NumCiclo { get; set; }
    }
}
