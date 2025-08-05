using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.ViewComponents.PropertySingle
{
    public class _PSCommentsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
