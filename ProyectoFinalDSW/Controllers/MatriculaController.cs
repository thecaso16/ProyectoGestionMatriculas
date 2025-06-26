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
            var matricula = await Task.Run(() => dao.GetByIdMatri(id));
            if (matricula == null)
                return NotFound($"No se encontró la matrícula con ID {id}");

            return Ok(matricula);
        }

        [HttpPost("InsertarMatricula")]
        public async Task<ActionResult<string>> InsertarMatricula([FromBody] Matricula matricula)
        {
           
            if (matricula == null
                || string.IsNullOrWhiteSpace(matricula.IdEstudiante)
                || matricula.IdCiclo <= 0)
            {
                return BadRequest("Faltan datos: se requieren IdEstudiante e IdCiclo.");
            }

            var mensaje = await Task.Run(() => dao.InsertMatri(matricula));
            return Ok(mensaje);
        }


    
        [HttpPut("ActualizarMatricula")]
        public async Task<ActionResult<string>> ActualizarMatricula([FromBody] Matricula matricula)
        {
            if (string.IsNullOrEmpty(matricula.IdMatricula))
                return BadRequest("ID de matrícula requerido.");

            var mensaje = await Task.Run(() => dao.UpdateMatri(matricula));
            return Ok(mensaje);
        }

     
        [HttpDelete("EliminarMatricula/{id}")]
        public async Task<ActionResult<string>> EliminarMatricula(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("ID requerido.");

            var mensaje = await Task.Run(() => dao.DeleteMatri(id));
            return Ok(mensaje);
        }
    }
}
