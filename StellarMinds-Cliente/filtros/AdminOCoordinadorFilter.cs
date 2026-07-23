using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StellarMinds_Cliente.filtros
{
    public class AdminOCoordinadorFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string token = context.HttpContext.Session.GetString("token");
            string rol = context.HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token) || (rol != "Administrador" && rol != "Coordinador"))
                context.Result = new RedirectToActionResult("Logout", "Usuario", null);
        }
    }
}
