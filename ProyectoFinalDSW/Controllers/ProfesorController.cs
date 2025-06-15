using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesorController : ControllerBase
    {
        private readonly profesorDAO dao = new();

        [HttpGet("ListarProfesors")]
        public async Task<ActionResult<List<Profesor>>> ListarProfesors()
        {
            var lista = await Task.Run(() => dao.GetAllProfesor());
            return Ok(lista);
        }

        [HttpGet("ObtenerProfesor/{id}")]
        public async Task<ActionResult<Profesor>> ObtenerProfesor(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdProfesor(id));
            return Ok(lista);
        }

        [HttpPost("InsertarProfesor")]
        public async Task<ActionResult<string>> InsertarProfesor([FromBody] Profesor profesor)
        {
            var mensaje = await Task.Run(() => dao.InsertProfesor(profesor));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarProfesor")]
        public async Task<ActionResult<string>> ActualizarProfesor([FromBody] Profesor profesor)
        {
            var mensaje = await Task.Run(() => dao.UpdateProfesor(profesor));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarProfesor/{id}")]
        public async Task<ActionResult<string>> EliminarProfesor(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteProfesor(id));
            return Ok(mensaje);
        }
    }
}
