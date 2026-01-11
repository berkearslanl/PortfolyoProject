using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.Controllers
{
    public class DashboardController : Controller
    {
        Context _context;

        public DashboardController(Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var enYüksekYetenek = _context.Skills.OrderByDescending(x => x.Value).FirstOrDefault();
            var enDüsükYetenek = _context.Skills.OrderBy(x => x.Value).FirstOrDefault();


            ViewBag.social = _context.SocialMedias.Count();
            ViewBag.yetenekSayisi = _context.Skills.Count();
            ViewBag.enYuksekYetenekAdi = enYüksekYetenek.Title;
            ViewBag.enYuksekYetenek = enYüksekYetenek.Value;
            ViewBag.enDüsükYetenekAdi = enDüsükYetenek.Title;
            ViewBag.enDüsükYetenek = enDüsükYetenek.Value;
            ViewBag.projeSayisi = _context.Porfolios.Count();
            ViewBag.referansSayisi = _context.Testimonials.Count();
            ViewBag.mesajSayisi = _context.Messages.Count();
            ViewBag.okunanMesajlar = _context.Messages.Where(x => x.IsRead == true).Count();
            ViewBag.okunmayanMesajlar = _context.Messages.Where(x => x.IsRead == false).Count();
            ViewBag.toplamDeneyim = _context.Experiences.Count();
            return View();
        }
    }
}
