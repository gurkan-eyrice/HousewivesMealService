using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.ViewComponents.PropertySingle
{
    public class _PSDetailsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
