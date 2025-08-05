using MamaBites_UI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Controllers
{
    public class CartController : Controller
    {
        [Authorize(Roles = "3")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
