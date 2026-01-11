using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _ContactComponentPartial:ViewComponent
    {
        Context _context;

        public _ContactComponentPartial(Context context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.title = _context.Contacts.Select(x => x.Title).FirstOrDefault();
            ViewBag.Description = _context.Contacts.Select(x => x.Description).FirstOrDefault();
            ViewBag.phone = _context.Contacts.Select(x => x.Phone).FirstOrDefault();
            ViewBag.mail = _context.Contacts.Select(x => x.Mail).FirstOrDefault();
            ViewBag.adress = _context.Contacts.Select(x => x.Adress).FirstOrDefault();
            return View();
        }
    }
}
