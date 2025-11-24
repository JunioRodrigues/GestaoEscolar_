using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

// Código Base
namespace GestaoEscolarWeb.TagHelpers
{
    public class InfoTagHelper : TagHelper
    {
        private readonly LinkGenerator _linkGenerator;

        public InfoTagHelper(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }

        // Mapeia os atributos do TagHelper no HTML
        public string Action { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Text { get; set; } = "Ver detalhes";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.BuildTag("a", "btn btn-info");

            var url=_linkGenerator.GetPathByTagHelper(Action, Controller, Area);

            output.BuildLink(url!);

            output.AddIcon("fa-solid fa-circle-info me-2", true);

            output.Content.SetContent(Text);

        }
    }
}
