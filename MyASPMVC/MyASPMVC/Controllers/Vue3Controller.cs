using Microsoft.AspNetCore.Mvc;

namespace MyASPMVC.Controllers
{
    public class Vue3Controller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
