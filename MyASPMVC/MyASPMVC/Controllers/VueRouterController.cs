using Microsoft.AspNetCore.Mvc;

namespace MyASPMVC.Controllers
{
    public class VueRouterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
