using Microsoft.AspNetCore.Mvc;

namespace TarefasDiariasPRO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Login", "Auth");
        }
    }
}
