using MamaBites_UI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    public class ListingController : Controller
    {
        [RestrictBranchAccess]
        public IActionResult Index()
        {
            return View();
        }
    }
}
