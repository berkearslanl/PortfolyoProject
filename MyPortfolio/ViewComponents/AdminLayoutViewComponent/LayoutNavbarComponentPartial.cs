using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents.AdminLayoutViewComponent
{
    public class LayoutNavbarComponentPartial:ViewComponent
    {
        Context _context;

        public LayoutNavbarComponentPartial(Context context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.todolist = _context.ToDoLists.Where(x => x.Status == false).Count();
            var values = _context.ToDoLists.Where(x => x.Status == false).ToList();
            return View(values);
        }
    }
}
