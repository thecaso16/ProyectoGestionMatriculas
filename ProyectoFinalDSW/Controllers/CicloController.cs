using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CicloController : ControllerBase
    {
        private readonly cicloDAO dao = new();

        [HttpGet("ListarCiclos")]
        public async Task<ActionResult<List<Ciclo>>> ListarCiclos()
        {
            var lista = await Task.Run(() => dao.GetAllCiclo());
            return Ok(lista);
        }

        [HttpGet("ObtenerCiclo/{id}")]
        public async Task<ActionResult<Ciclo>> ObtenerCiclo(int id)
        {
            var lista = await Task.Run(() => dao.GetByIdCiclo(id));
            return Ok(lista);
        }

        [HttpPost("InsertarCiclo")]
        public async Task<ActionResult<string>> InsertarCiclo([FromBody] Ciclo ciclo)
        {
            var mensaje = await Task.Run(() => dao.InsertCiclo(ciclo));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarCiclo")]
        public async Task<ActionResult<string>> ActualizarCiclo([FromBody] Ciclo ciclo)
        {
            var mensaje = await Task.Run(() => dao.UpdateCiclo(ciclo));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarCiclo/{id}")]
        public async Task<ActionResult<string>> EliminarCiclo(int id)
        {
            var mensaje = await Task.Run(() => dao.DeleteCiclo(id));
            return Ok(mensaje);
        }
    }
}
