using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    public class BranchMainController : Controller
    {
        [Authorize(Roles = "4")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
