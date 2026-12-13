#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users.ConfigModels
{
    public class EmailConfViewModel
    {
        [Required(ErrorMessage = "Introduce un email")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Introduce un email valido")]
        [EmailAddress(ErrorMessage = "Introduce un email valido")]
        [StringLength(50, ErrorMessage = "El correo no puede superar los 50 caracteres.")]
        public string Email { get; set; }

        // se rellena SOLO en la vista
        [Required(ErrorMessage = "Introduce tu contraseña actual")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string Password { get; set; } = "";
    }
}
