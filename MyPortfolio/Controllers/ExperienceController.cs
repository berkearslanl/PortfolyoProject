using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class ExperienceController : Controller
    {
        Context _context;

        public ExperienceController(Context context)
        {
            _context = context;
        }

        public IActionResult ExperinceList()
        {
            var values = _context.Experiences.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult NewExperience()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewExperience(Experience p)
        {
            _context.Experiences.Add(p);
            _context.SaveChanges();
            TempData["DeneyimEklendi"] = "Deneyim ekleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("ExperinceList");
        }
        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var updatedvalue = _context.Experiences.Find(id);
            return View(updatedvalue);
        }
        [HttpPost]
        public IActionResult UpdateExperience(Experience p)
        {
            _context.Experiences.Update(p);
            _context.SaveChanges();
            TempData["DeneyimGuncellendi"] = "Deneyim güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("ExperinceList");
        }
        public IActionResult DeleteExperience(int id)
        {
            var deletedvalue = _context.Experiences.Find(id);
            if (deletedvalue != null)
            {
                _context.Experiences.Remove(deletedvalue);
                _context.SaveChanges();
                TempData["DeneyimSilindi"] = "Deneyim silme işlemi başarıyla gerçekleştirildi!";
            }
            return RedirectToAction("ExperinceList");
        }
    }
}
