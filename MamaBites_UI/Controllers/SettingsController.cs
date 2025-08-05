using MamaBites_UI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    [RestrictBranchAccess]
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
