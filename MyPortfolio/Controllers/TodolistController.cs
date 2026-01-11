using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.Controllers
{
    public class TodolistController : Controller
    {
        Context _context;

        public TodolistController(Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var values = _context.ToDoLists.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult TodolistAdd()
        {
            return View();
        }
        [HttpPost]
        public IActionResult TodolistAdd(ToDoList p)
        {
            p.Status = false;
            _context.ToDoLists.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult TodolistDelete(int id)
        {
            var values = _context.ToDoLists.Find(id);
            _context.ToDoLists.Remove(values);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult TodolistUpdate(int id)
        {
            var values = _context.ToDoLists.Find(id);
            return View(values);
        }
        [HttpPost]
        public IActionResult TodolistUpdate(ToDoList p)
        {
            _context.ToDoLists.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult TodolistYapıldıYap(int id)
        {
            var values = _context.ToDoLists.Find(id);
            values.Status = true;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult TodolistYapılmadıYap(int id)
        {
            var values = _context.ToDoLists.Find(id);
            values.Status = false;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
