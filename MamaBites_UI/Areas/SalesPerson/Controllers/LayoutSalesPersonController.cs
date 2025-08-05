using Microsoft.AspNetCore.Mvc;

namespace MamaBites_UI.Areas.SalesPerson.Controllers
{
    [Area("SalesPerson")]
    public class LayoutSalesPersonController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
