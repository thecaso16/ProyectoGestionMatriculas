using ProyectoFinalDSW_MVC.Models;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW_MVC.Models
{
    public class Profesor
    {
        [Key, StringLength(5)]
        public string? IdProfesor { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(100)]
        public string? Apellido { get; set; }

        [Required, StringLength(8), RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")]
        public string? Dni { get; set; }

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        [RegularExpression(@"^9\d{8}$", ErrorMessage = "El celular debe comenzar con 9 y tener 9 dígitos.")]
        public string? Celular { get; set; }

        [StringLength(150)]
        public string? Direccion { get; set; }

        public string? FechaContratacion { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
