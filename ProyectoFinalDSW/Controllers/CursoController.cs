using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly cursoDAO dao = new();
        [HttpGet("ListarCursos")]
        public async Task<ActionResult<List<Curso>>> ListarCursos()
        {
            var lista = await Task.Run(() => dao.GetAllCurso());
            return Ok(lista);
        }

        [HttpGet("ObtenerCurso/{id}")]
        public async Task<ActionResult<Curso>> ObtenerCurso(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdCurso(id));
            return Ok(lista);
        }

        [HttpPost("InsertarCurso")]
        public async Task<ActionResult<string>> InsertarCurso([FromBody] Curso curso)
        {
            var mensaje = await Task.Run(() => dao.InsertCurso(curso));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarCurso")]
        public async Task<ActionResult<string>> ActualizarCurso([FromBody] Curso curso)
        {
            var mensaje = await Task.Run(() => dao.UpdateCurso(curso));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarCurso/{id}")]
        public async Task<ActionResult<string>> EliminarCurso(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteCurso(id));
            return Ok(mensaje);
        }
    }
}
