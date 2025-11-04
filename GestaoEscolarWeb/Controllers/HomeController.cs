using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolarWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
