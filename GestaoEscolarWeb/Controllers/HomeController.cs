using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolarWeb.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "Admin, Professor")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
