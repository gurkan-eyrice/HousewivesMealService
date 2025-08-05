using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace MamaBites_UI.Filters
{
    public class RestrictBranchAccessAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            var roleClaim = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (roleClaim == "4") // Şube rolü
            {
                var controller = context.RouteData.Values["controller"]?.ToString();
                bool isBranchPanel = controller == "BranchActiveOrders";

                if (!isBranchPanel)
                {
                    await context.HttpContext.SignOutAsync(JwtBearerDefaults.AuthenticationScheme);
                    context.Result = new RedirectToActionResult("Index", "Login", null);
                    return;
                }
            }

            await next(); // Eğer sorun yoksa devam et
        }

    }
}
