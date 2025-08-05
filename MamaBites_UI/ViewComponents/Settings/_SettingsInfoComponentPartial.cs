using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.ViewComponents.Settings
{
    public class _SettingsInfoComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
