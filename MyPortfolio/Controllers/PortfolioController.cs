using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class PortfolioController : Controller
    {
        Context _context;

        public PortfolioController(Context context)
        {
            _context = context;
        }

        public IActionResult PortfolioList()
        {
            var values = _context.Porfolios.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult NewProject()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewProject(Portfolio p)
        {
            _context.Porfolios.Add(p);
            _context.SaveChanges();
            TempData["PortfolyoEklendi"] = "Proje ekleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("PortfolioList");
        }
        [HttpGet]
        public IActionResult UpdateProject(int id)
        {
            var updatedvalue = _context.Porfolios.Find(id);
            return View(updatedvalue);
        }
        [HttpPost]
        public IActionResult UpdateProject(Portfolio p)
        {
            _context.Porfolios.Update(p);
            _context.SaveChanges();
            TempData["PortfolyoGuncellendi"] = "Proje güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("PortfolioList");
        }
        public IActionResult DeleteProject(int id)
        {
            var deletedvalue = _context.Porfolios.Find(id);
            if (deletedvalue != null)
            {
                _context.Porfolios.Remove(deletedvalue);
                _context.SaveChanges();
                TempData["PortfolyoSilindi"] = "Proje silme işlemi başarıyla gerçekleştirildi!";
            }
            return RedirectToAction("PortfolioList");
        }
    }
}
