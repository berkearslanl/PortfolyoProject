using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class MessageController : Controller
    {
        Context _context;

        public MessageController(Context context)
        {
            _context = context;
        }
        public IActionResult MessageList()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult SendMessage()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SendMessage(Message p)
        {
            p.SendDate = DateTime.Now;
            p.IsRead = false;
            _context.Messages.Add(p);
            _context.SaveChanges();
            TempData["MessageSending"] = "Mesajınız başarıyla gönderildi. Teşekkürler!";
            return RedirectToAction("Index", "Main");
        }
        public IActionResult MessageRead(int id)
        {
            var degerid = _context.Messages.Find(id);
            if (degerid==null)
            {
                return NotFound();
            }
            degerid.IsRead = true;
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }
        public IActionResult MessageNotRead(int id)
        {
            var degerid = _context.Messages.Find(id);
            if (degerid == null)
            {
                return NotFound();
            }
            degerid.IsRead = false;
            _context.SaveChanges();
            return RedirectToAction("MessageList");
        }
    }
}
