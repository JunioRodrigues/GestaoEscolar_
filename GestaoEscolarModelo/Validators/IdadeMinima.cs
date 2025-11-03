using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Validators
{
    public class IdadeMinima : ValidationAttribute, IClientModelValidator
    {
        // create private property
        private int _idadeMinima;

        // constructor 
        public IdadeMinima(int anos)
        {
            _idadeMinima = anos;
        }

        protected override ValidationResult IsValid(object? value, ValidationContext ctx)
        {
            if(value is DateTime)
            {
                DateTime verificarData = (DateTime)value;
                verificarData = verificarData.AddYears(_idadeMinima);
                if (verificarData <= DateTime.Today)
                {
                    return ValidationResult.Success!;
                }
            }

            return new ValidationResult(GetMsg(ctx.DisplayName ?? "Data"));
        }

        public void AddValidation(ClientModelValidationContext ctx)
        {
            if (!ctx.Attributes.ContainsKey("data-val"))
            {
                ctx.Attributes.Add("data-val", "true");
            }
            ctx.Attributes.Add("data-val-idademinima-anos", _idadeMinima.ToString());
            ctx.Attributes.Add("data-va-idademinima", GetMsg(ctx.ModelMetadata.DisplayName ?? ctx.ModelMetadata.Name ?? "Data"));
        }

        private string GetMsg(string nome) => base.ErrorMessage ?? $"{nome} deve ter pelos menos 15 anos de idade";
    }
}
