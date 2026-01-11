using Microsoft.AspNetCore.Mvc;

namespace MyPortfolio.ViewComponents.AdminLayoutViewComponent
{
    public class LayoutScriptsComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
