using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class SocialMediaController : Controller
    {
        Context _context;

        public SocialMediaController(Context context)
        {
            _context = context;
        }
        public IActionResult SocialMediaList()
        {
            var values = _context.SocialMedias.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult NewSocialMedia()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewSocialMedia(SocialMedia p)
        {
            _context.SocialMedias.Add(p);
            _context.SaveChanges();
            TempData["SosyalMedyaEklendi"] = "Sosyal Medya ekleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("SocialMediaList");
        }
        [HttpGet]
        public IActionResult UpdateSocialMedia(int id)
        {
            var updatedvalue = _context.SocialMedias.Find(id);
            return View(updatedvalue);
        }
        [HttpPost]
        public IActionResult UpdateSocialMedia(SocialMedia p)
        {
            _context.SocialMedias.Update(p);
            _context.SaveChanges();
            TempData["SosyalMedyaGuncellendi"] = "Sosyal Medya güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("SocialMediaList");
        }
        public IActionResult DeleteSocialMedia(int id)
        {
            var deletedvalue = _context.SocialMedias.Find(id);
            if (deletedvalue != null)
            {
                _context.SocialMedias.Remove(deletedvalue);
                _context.SaveChanges();
                TempData["SosyalMedyaSilindi"] = "Sosyal Medya silme işlemi başarıyla gerçekleştirildi!";
            }
            return RedirectToAction("SocialMediaList");
        }
    }
}
