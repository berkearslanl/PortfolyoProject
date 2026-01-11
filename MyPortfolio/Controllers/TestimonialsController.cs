using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class TestimonialsController : Controller
    {
        Context _context;

        public TestimonialsController(Context context)
        {
            _context = context;
        }
        public IActionResult TestimonialsList()
        {
            var values = _context.Testimonials.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult NewTestimonial()
        {
            return View();
        }
        [HttpPost]
        public IActionResult NewTestimonial(Testimonial p)
        {
            _context.Testimonials.Add(p);
            _context.SaveChanges();
            TempData["ReferansEklendi"] = "Referans ekleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("TestimonialsList");
        }
        [HttpGet]
        public IActionResult UpdateTestimonial(int id)
        {
            var updatedvalue = _context.Testimonials.Find(id);
            return View(updatedvalue);
        }
        [HttpPost]
        public IActionResult UpdateTestimonial(Testimonial p)
        {
            _context.Testimonials.Update(p);
            _context.SaveChanges();
            TempData["ReferansGuncellendi"] = "Referans güncelleme işlemi başarıyla gerçekleştirildi!";
            return RedirectToAction("TestimonialsList");
        }
        public IActionResult DeleteTestimonial(int id)
        {
            var deletedvalue = _context.Testimonials.Find(id);
            if (deletedvalue != null)
            {
                _context.Testimonials.Remove(deletedvalue);
                _context.SaveChanges();
                TempData["ReferansSilindi"] = "Referans silme işlemi başarıyla gerçekleştirildi!";
            }
            return RedirectToAction("TestimonialsList");
        }
    }
}
