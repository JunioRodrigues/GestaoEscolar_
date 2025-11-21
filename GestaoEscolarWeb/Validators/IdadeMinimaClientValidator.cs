using GestaoEscolarModelo.Validators;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestaoEscolarWeb.Validators
{
    public class IdadeMinimaClientValidator : IdadeMinimaAttribute, IClientModelValidator
    {
        public IdadeMinimaClientValidator(int anos) : base(anos)
        {
        }
        public void AddValidation(ClientModelValidationContext ctx)
        {
            if (!ctx.Attributes.ContainsKey("data-val"))
            {
                ctx.Attributes.Add("data-val", "true");
            }

            ctx.Attributes.Add("data-val-idademinima-anos", IdadeMinima.ToString());
            ctx.Attributes.Add("data-va-idademinima", GetMsg(ctx.ModelMetadata.DisplayName ?? ctx.ModelMetadata.Name ?? "Data"));
        }
    }
}
