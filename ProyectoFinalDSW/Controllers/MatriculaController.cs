using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatriculaController : ControllerBase
    {
        private readonly matriculaDAO dao = new();

        [HttpGet("ListarMatriculas")]
        public async Task<ActionResult<List<Matricula>>> ListarMatriculas()
        {
            var lista = await Task.Run(() => dao.GetAllMatri());
            return Ok(lista);
        }

        [HttpGet("ObtenerMatricula/{id}")]
        public async Task<ActionResult<Matricula>> ObtenerMatricula(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdMatri(id));
            return Ok(lista);
        }

        [HttpPost("InsertarMatricula")]
        public async Task<ActionResult<string>> InsertarMatricula([FromBody] Matricula matricula)
        {
            var mensaje = await Task.Run(() => dao.InsertMatri(matricula));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarMatricula")]
        public async Task<ActionResult<string>> ActualizarMatricula([FromBody] Matricula matricula)
        {
            var mensaje = await Task.Run(() => dao.UpdateMatri(matricula));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarMatricula/{id}")]
        public async Task<ActionResult<string>> EliminarMatricula(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteMatri(id));
            return Ok(mensaje);
        }
    }
}
