using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.Controllers
{
    public class MainController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
