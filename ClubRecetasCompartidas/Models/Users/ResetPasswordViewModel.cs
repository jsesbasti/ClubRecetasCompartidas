#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Introduce tu usuario.")]
        [StringLength(20, ErrorMessage = "El usuario no puede superar los 20 caracteres.")]
        [Display(Name = "Usuario (NickName)")]
        public string NickName { get; set; }

        [Required(ErrorMessage = "Introduce el código que te hemos enviado.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "El código tiene 6 dígitos.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "Introduce una contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [DataType(DataType.Password)]
        [Display(Name = "Repetir nueva contraseña")]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }
}
