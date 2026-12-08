#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models
{
    public class UsuarioViewModel
    {
        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        [Display(Name = "NickName")]
        public string NickName { get; set; }

        [Required(ErrorMessage = "El Password es obligatorio")]
        [StringLength(50, ErrorMessage = "El Password no puede exceder los 50 caracteres")]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}
