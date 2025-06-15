using System.ComponentModel.DataAnnotations;

namespace ProyectoFinalDSW.Models
{
    public class Usuario
    {
        [Key]
        public string? IdUsuario { get; set; }

        [Required, MaxLength(100), EmailAddress]
        public string? Correo { get; set; }

        [Required, MaxLength(100)]
        public string? Contrasena { get; set; }

        [Required, MaxLength(20)]
        public string? TipoUsuario { get; set; }
    }
}
