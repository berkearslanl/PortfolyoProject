using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class ContactController : Controller
    {
        Context _context;

        public ContactController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var values = _context.Contacts.FirstOrDefault();
            return View(values);
        }
        [HttpPost]
        public IActionResult Index(Contact p)
        {
            _context.Contacts.Update(p);
            _context.SaveChanges();
            TempData["İletisimGuncellendi"] = "İletişim bilgileri güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("Index");
        }
    }
}
