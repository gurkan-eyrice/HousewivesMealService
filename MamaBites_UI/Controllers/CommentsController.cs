using MamaBites_UI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    public class CommentsController : Controller
    {
        [RestrictBranchAccess]
        public IActionResult Index()
        {
            return View();
        }
    }
}
