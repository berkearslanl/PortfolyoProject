using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _ProjectComponentPartial:ViewComponent
    {
        Context _context;

        public _ProjectComponentPartial(Context context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Porfolios.ToList();
            return View(values);
        }
    }
}
