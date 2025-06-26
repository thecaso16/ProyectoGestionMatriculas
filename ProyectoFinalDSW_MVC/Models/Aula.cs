using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Aula
    {
        [Key, StringLength(3), RegularExpression(@"^(100|[1-3][0-9]{2}|400)$", ErrorMessage = "IdAula debe estar entre 100 y 400.")]
        public string? IdAula { get; set; }

        public string? IdSede { get; set; }     
        public string? IdCampus { get; set; }   

        public Sede? Sede { get; set; }         
        public Campus? Campus { get; set; }     

        [Range(1, 29, ErrorMessage = "El aforo debe ser menor a 30.")]
        public int? Aforo { get; set; }

        [StringLength(50)]
        public string? Tipo { get; set; }
    }
}