using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents.AdminLayoutViewComponent
{
    public class LayoutHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
