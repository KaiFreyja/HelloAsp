using Microsoft.AspNetCore.Mvc;

namespace MyASPMVC.Controllers
{
    public class TestIframeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Child()   // 對應 chid.cshtml
        {
            return View("chid");       // Views/Home/chid.cshtml
        }
    }
}
