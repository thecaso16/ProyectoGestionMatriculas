using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProyectoFinalDSW_MVC.Filters
{
    public class AuthorizePorRolAttribute : ActionFilterAttribute
    {
        private readonly string[] _rolesPermitidos;

        public AuthorizePorRolAttribute(params string[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var tipoUsuario = context.HttpContext.Session.GetString("TipoUsuario");

            if (string.IsNullOrEmpty(tipoUsuario) || !_rolesPermitidos.Contains(tipoUsuario))
            {
                context.Result = new RedirectToActionResult("AccesoDenegado", "Login", null);
            }
        }
    }
}
