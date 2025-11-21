using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Validators
{
    public class IdadeMinimaAttribute : ValidationAttribute
    {
        public int IdadeMinima { get;  }

        // constructor 
        public IdadeMinimaAttribute(int anos)
        {
            IdadeMinima = anos;
        }

        protected override ValidationResult IsValid(object? value, ValidationContext ctx)
        {
            if (value is DateTime)
            {
                DateTime verificarData = (DateTime)value;
                verificarData = verificarData.AddYears(IdadeMinima);
                if (verificarData <= DateTime.Today)
                {
                    return ValidationResult.Success!;
                }
            }

            return new ValidationResult(GetMsg(ctx.DisplayName ?? "Data"));
        }

        public string GetMsg(string nome) => base.ErrorMessage ?? $"{nome} deve ter pelos menos 15 anos de idade";
    }
}
