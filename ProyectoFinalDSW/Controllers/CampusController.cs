using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampusController : ControllerBase
    {
        private readonly campusDAO dao = new();

        [HttpGet("ListarCampuss")]
        public async Task<ActionResult<List<Campus>>> ListarCampuss()
        {
            var lista = await Task.Run(() => dao.GetAllCampus());
            return Ok(lista);
        }

        [HttpGet("ObtenerCampus/{id}")]
        public async Task<ActionResult<Campus>> ObtenerCampus(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdCampus(id));
            return Ok(lista);
        }

        [HttpPost("InsertarCampus")]
        public async Task<ActionResult<string>> InsertarCampus([FromBody] Campus campus)
        {
            var mensaje = await Task.Run(() => dao.InsertCampus(campus));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarCampus")]
        public async Task<ActionResult<string>> ActualizarCampus([FromBody] Campus campus)
        {
            var mensaje = await Task.Run(() => dao.UpdateCampus(campus));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarCampus/{id}")]
        public async Task<ActionResult<string>> EliminarCampus(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteCampus(id));
            return Ok(mensaje);
        }
    }
}
