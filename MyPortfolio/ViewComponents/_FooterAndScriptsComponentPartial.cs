using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _FooterAndScriptsComponentPartial:ViewComponent
    {
        Context _context;

        public _FooterAndScriptsComponentPartial(Context context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.SocialMedias.ToList();
            return View(values);
        }
    }
}
