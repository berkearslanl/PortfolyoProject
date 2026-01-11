using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class AboutController : Controller
    {
        Context _context;

        public AboutController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var values = _context.Abouts.FirstOrDefault();
            return View(values);
        }
        [HttpPost]
        public IActionResult Index(About p)
        {
            _context.Abouts.Update(p);
            _context.SaveChanges();
            TempData["HakkimdaGuncellendi"] = "Hakkımda güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("Index");
        }
    }
}
