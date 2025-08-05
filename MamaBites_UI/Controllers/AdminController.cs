using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        [Authorize(Roles = "1")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
