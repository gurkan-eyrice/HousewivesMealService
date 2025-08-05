using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.ViewComponents.Contact
{
    public class _ContactEmailComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
