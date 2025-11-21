using GestaoEscolarWeb.Validators;

namespace GestaoEscolarWeb.Models.ViewModel
{
    public class AlunoViewModel
    {
        [IdadeMinimaClientValidator(15, ErrorMessage = "A idade minima de inscrição é de 15 anos")]
        public DateTime DataNascimeto { get; set; }
    }
}