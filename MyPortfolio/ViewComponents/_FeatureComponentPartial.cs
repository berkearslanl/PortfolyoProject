using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DAL.Context;
using MyPortfolio.DAL.Entities;

namespace MyPortfolio.ViewComponents
{
    public class _FeatureComponentPartial:ViewComponent
    {
        Context context = new Context();

        public IViewComponentResult Invoke()
        {
            var values = context.Features.ToList();   
            return View(values);
        }
    }
}
