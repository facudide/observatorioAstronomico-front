using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StellarMinds_Cliente.filtros
{
    public class SoloSocioFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string token = context.HttpContext.Session.GetString("token");
            string rol = context.HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token) || rol != "Socio")
                context.Result = new RedirectToActionResult("Logout", "Usuario", null);
        }
    }
}
