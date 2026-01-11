using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents.AdminLayoutViewComponent
{
    public class LayoutFooterComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
