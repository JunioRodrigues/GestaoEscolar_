using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarWeb.Models.ViewModel
{
    // View Model
    public class LoginViewModel
    {
        [Display(Name = "Utilizador")]
        [Required(ErrorMessage = "Por favor inserir o username")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor inserir a password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string ReturnUrl { get; set; } = string.Empty;
    }
}
