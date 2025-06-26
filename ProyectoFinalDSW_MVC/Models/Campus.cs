using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Campus
    {
        [Key, StringLength(1)]
        public string? IdCampus { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        public string? IdSede { get; set; }  

        public Sede? Sede { get; set; }      
    }
}
