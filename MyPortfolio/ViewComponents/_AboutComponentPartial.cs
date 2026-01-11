using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;

namespace MyPortfolio.ViewComponents
{
    public class _AboutComponentPartial:ViewComponent
    {
        Context context = new Context();
        public IViewComponentResult Invoke()
        {
            ViewBag.title = context.Abouts.Select(x => x.Title).FirstOrDefault();
            ViewBag.subDesc = context.Abouts.Select(x => x.SubDescription).FirstOrDefault();
            ViewBag.details = context.Abouts.Select(x => x.Details).FirstOrDefault();
            return View();
        }
    }
}
