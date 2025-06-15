using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW_MVC.Filters;

namespace ProyectoFinalDSW_MVC.Controllers
{
    [AuthorizePorRol("Administrador")]
    public class AdministradorController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
