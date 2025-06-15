using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarreraController : ControllerBase
    {
        private readonly carreraDAO dao = new();

        [HttpGet("ListarCarreras")]
        public async Task<ActionResult<List<Carrera>>> ListarCarreras()
        {
            var lista = await Task.Run(() => dao.GetAllCarr());
            return Ok(lista);
        }

        [HttpGet("ObtenerCarrera/{id}")]
        public async Task<ActionResult<Carrera>> ObtenerCarrera(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdCarr(id));
            return Ok(lista);
        }

        [HttpPost ("InsertarCarrera")]
        public async Task<ActionResult<string>> InsertarCarrera([FromBody] Carrera carrera)
        {
            var mensaje = await Task.Run(() => dao.InsertCarr(carrera));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarCarrera")]
        public async Task<ActionResult<string>> ActualizarCarrera([FromBody] Carrera carrera)
        {
            var mensaje = await Task.Run(() => dao.UpdateCarr(carrera));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarCarrera/{id}")]
        public async Task<ActionResult<string>> EliminarCarrera(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteCarr(id));
            return Ok(mensaje);
        }
    }
}
