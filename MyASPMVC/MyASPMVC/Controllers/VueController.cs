using Microsoft.AspNetCore.Mvc;

namespace MyASPMVC.Controllers
{
    public class VueController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
