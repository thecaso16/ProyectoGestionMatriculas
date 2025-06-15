using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AulaController : ControllerBase
    {
        private readonly aulaDAO dao = new();

        [HttpGet("ListarAulas")]
        public async Task<ActionResult<List<Aula>>> ListarAulas()
        {
            var lista = await Task.Run(() => dao.GetAllAula());
            return Ok(lista);
        }

        [HttpGet("ObtenerAula/{id}")]
        public async Task<ActionResult<Aula>> ObtenerAula(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdAula(id));
            return Ok(lista);
        }

        [HttpPost("InsertarAula")]
        public async Task<ActionResult<string>> InsertarAula([FromBody] Aula aula)
        {
            var mensaje = await Task.Run(() => dao.InsertAula(aula));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarAula")]
        public async Task<ActionResult<string>> ActualizarAula([FromBody] Aula aula)
        {
            var mensaje = await Task.Run(() => dao.UpdateAula(aula));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarAula/{id}")]
        public async Task<ActionResult<string>> EliminarAula(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteAula(id));
            return Ok(mensaje);
        }
    }
}
