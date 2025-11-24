using GestaoEscolarWeb.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolarWeb.Components
{
    public class CardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string title, int? count=null, string? iconClass=null, string? textClassCss=null)
        {
            var model = new CardViewModel
            {
                Title = title,
                Count = count,
                IconClass = iconClass!,
                TextColorClass = textClassCss!
            };
            return View(model);
        }
    }
}