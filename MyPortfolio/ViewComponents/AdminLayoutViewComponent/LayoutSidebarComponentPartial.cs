using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents.AdminLayoutViewComponent
{
    public class LayoutSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
