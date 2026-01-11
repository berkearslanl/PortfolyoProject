using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class FeatureController : Controller
    {
        Context _context;

        public FeatureController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var values = _context.Features.FirstOrDefault();
            return View(values);
        }
        [HttpPost]
        public IActionResult Index(Feature p)
        {
            _context.Features.Update(p);
            _context.SaveChanges();
            TempData["OnecikanGuncellendi"] = "Öne çıkan alan güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("Index");
        }
    }
}
