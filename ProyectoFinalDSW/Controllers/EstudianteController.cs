using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly estudianteDAO dao = new();

        [HttpGet("ListarEstudiantes")]
        public async Task<ActionResult<List<Estudiante>>> ListarEstudiantes()
        {
            var lista = await Task.Run(() => dao.GetAllEstudiante());
            return Ok(lista);
        }

        [HttpGet("ObtenerEstudiante/{id}")]
        public async Task<ActionResult<Estudiante>> ObtenerEstudiante(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdEstudiante(id));
            if (lista == null)
                return NotFound($"Estudiante con Id {id} no encontrado");
            return Ok(lista);
        }

        [HttpPost("InsertarEstudiante")]
        public async Task<ActionResult<string>> InsertarEstudiante([FromBody] Estudiante estudiante)
        {
            if (estudiante == null)
                return BadRequest("Datos inválidos");

            var mensaje = await Task.Run(() => dao.InsertEstudiante(estudiante));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarEstudiante")]
        public async Task<ActionResult<string>> ActualizarEstudiante([FromBody] Estudiante estudiante)
        {
            if (estudiante == null || string.IsNullOrEmpty(estudiante.IdEstudiante))
                return BadRequest("Datos inválidos o Id faltante");

            var mensaje = await Task.Run(() => dao.UpdateEstudiante(estudiante));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarEstudiante/{id}")]
        public async Task<ActionResult<string>> EliminarEstudiante(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Id inválido");

            var mensaje = await Task.Run(() => dao.DeleteEstudiante(id));
            return Ok(mensaje);
        }
    }
}