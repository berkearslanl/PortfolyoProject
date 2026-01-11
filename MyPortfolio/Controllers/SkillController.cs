using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class SkillController : Controller
    {
        Context _context;

        public SkillController(Context context)
        {
            _context = context;
        }
        public IActionResult SkillList()
        {
            var values = _context.Skills.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult NewSkill()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewSkill(Skill p)
        {
            _context.Skills.Add(p);
            _context.SaveChanges();
            TempData["YetenekEklendi"] = "Yetenek ekleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("SkillList");
        }
        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            var updatedvalue = _context.Skills.Find(id);
            return View(updatedvalue);
        }
        [HttpPost]
        public IActionResult UpdateSkill(Skill p)
        {
            _context.Skills.Update(p);
            _context.SaveChanges();
            TempData["YetenekGuncellendi"] = "Yetenek güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("SkillList");
        }
        public IActionResult DeleteSkill(int id)
        {
            var deletedvalue = _context.Skills.Find(id);
            if (deletedvalue != null)
            {
                _context.Skills.Remove(deletedvalue);
                _context.SaveChanges();
                TempData["YetenekSilindi"] = "Yetenek silme işlemi başarıyla gerçekleştirildi!";
            }
            return RedirectToAction("SkillList");
        }
    }
}
