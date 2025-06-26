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
            var detalle = await Task.Run(() => dao.GetByIdDet(id));
            if (detalle == null)
                return NotFound($"Detalle con ID '{id}' no encontrado.");

            return Ok(detalle);
        }

       
        [HttpPost("InsertarDetalleMatricula")]
        public async Task<ActionResult<string>> InsertarDetalleMatricula([FromBody] DetalleMatricula detalle)
        {
            if (detalle == null)
                return BadRequest("Detalle inválido.");

            var mensaje = await Task.Run(() => dao.InsertDet(detalle));
            return Ok(mensaje);
        }

 
        [HttpPut("ActualizarDetalleMatricula")]
        public async Task<ActionResult<string>> ActualizarDetalleMatricula([FromBody] DetalleMatricula detalle)
        {
            if (detalle == null || string.IsNullOrEmpty(detalle.IdDetalle))
                return BadRequest("Detalle inválido o falta ID.");

            var mensaje = await Task.Run(() => dao.UpdateDet(detalle));
            return Ok(mensaje);
        }

   
        [HttpDelete("EliminarDetalleMatricula/{id}")]
        public async Task<ActionResult<string>> EliminarDetalleMatricula(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("ID inválido.");

            var mensaje = await Task.Run(() => dao.DeleteDet(id));
            return Ok(mensaje);
        }
    }
}
