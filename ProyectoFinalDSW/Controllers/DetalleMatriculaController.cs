using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetalleMatriculaController : ControllerBase
    {
        private readonly detallematriculaDAO dao = new();

        [HttpGet("ListarDetalleMatriculas")]
        public async Task<ActionResult<List<DetalleMatricula>>> ListarDetalleMatriculas()
        {
            var lista = await Task.Run(() => dao.GetAllDet());
            return Ok(lista);
        }

        [HttpGet("ObtenerDetalleMatricula/{id}")]
        public async Task<ActionResult<DetalleMatricula>> ObtenerDetalleMatricula(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdDet(id));
            return Ok(lista);
        }

        [HttpPost("InsertarDetalleMatricula")]
        public async Task<ActionResult<string>> InsertarDetalleMatricula([FromBody] DetalleMatricula campus)
        {
            var mensaje = await Task.Run(() => dao.InsertDet(campus));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarDetalleMatricula")]
        public async Task<ActionResult<string>> ActualizarDetalleMatricula([FromBody] DetalleMatricula campus)
        {
            var mensaje = await Task.Run(() => dao.UpdateDet(campus));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarDetalleMatricula/{id}")]
        public async Task<ActionResult<string>> EliminarDetalleMatricula(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteDet(id));
            return Ok(mensaje);
        }
    }
}
