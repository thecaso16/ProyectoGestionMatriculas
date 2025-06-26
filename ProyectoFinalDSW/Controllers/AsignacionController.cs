using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsignacionController : ControllerBase
    {
        private readonly asignacionDAO dao = new();


        [HttpGet("ListarAsignacions")]
        public async Task<ActionResult<List<Asignacion>>> ListarAsignacions()
        {
            var lista = await Task.Run(() => dao.GetAllAsignacion());
            return Ok(lista);
        }


        [HttpGet("ObtenerAsignacion/{id}")]
        public async Task<ActionResult<Asignacion>> ObtenerAsignacion(string id)
        {
            var asignacion = await Task.Run(() => dao.GetByIdAsignacion(id));
            return Ok(asignacion);
        }


        [HttpPost("InsertarAsignacion")]
        public async Task<ActionResult<string>> InsertarAsignacion([FromBody] Asignacion asignacion)
        {
            var mensaje = await Task.Run(() => dao.InsertAsignacion(asignacion));
            return Ok(mensaje);
        }



        [HttpPut("ActualizarAsignacion")]
        public async Task<ActionResult<string>> ActualizarAsignacion([FromBody] Asignacion asignacion)
        {
            var mensaje = await Task.Run(() => dao.UpdateAsignacion(asignacion));
            return Ok(mensaje);
        }


        [HttpDelete("EliminarAsignacion/{id}")]
        public async Task<ActionResult<string>> EliminarAsignacion(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteAsignacion(id));
            return Ok(mensaje);
        }
    }
}
