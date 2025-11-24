using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace GestaoEscolarWeb.TagHelpers
{
    public static class TagHelperExtensions
    {
        public static void AppendCssClass(this TagHelperAttributeList list, string newCssClasses)
        {
            string oldClasses = list["class"]?.Value.ToString() ?? "";
            string cssClasses = (string.IsNullOrEmpty(oldClasses)) ? newCssClasses : $"{oldClasses} {newCssClasses}";
            list.SetAttribute("class", cssClasses);
        }

        public static void BuildTag(this TagHelperOutput output, string tagName, string classNames, TagMode tagMode=TagMode.StartTagAndEndTag)
        {
            output.TagName = tagName;
            output.TagMode = tagMode;
            if (!string.IsNullOrEmpty(classNames))
            {
                output.Attributes.AppendCssClass(classNames);
            }
        }

        public static void AddIcon(this TagHelperOutput output, string iconClasse, bool prepend=true)
        {
            TagBuilder icon = new TagBuilder("i");
            icon.AddCssClass(iconClasse);

            if(prepend)
            {
                output.PreContent.AppendHtml(icon);
            }
            else
            {
                output.PostContent.AppendHtml(icon);
            }
        }

        public static void BuildLink(this TagHelperOutput output, string url)
        {
            output.Attributes.SetAttribute("href", url);
        }

        public static string? GetPathByTagHelper(this LinkGenerator linkGenerator, string action, string controller, string area)
        {
            var routeValues = new RouteValueDictionary();
            routeValues.Add("Action", action);
            routeValues.Add("Controller", controller);
            if (!string.IsNullOrEmpty(area))
            {
                routeValues.Add("Area", area);
            }

            return linkGenerator.GetPathByAction(action, controller, routeValues);
        }
    }
}
