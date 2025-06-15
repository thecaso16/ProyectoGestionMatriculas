using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SedeController : ControllerBase
    {
        private readonly sedeDAO dao = new();

        [HttpGet("ListarSedes")]
        public async Task<ActionResult<List<Sede>>> ListarSedes()
        {
            var lista = await Task.Run(() => dao.GetAllSede());
            return Ok(lista);
        }

        [HttpGet("ObtenerSede/{id}")]
        public async Task<ActionResult<Sede>> ObtenerSede(int id)
        {
            var lista = await Task.Run(() => dao.GetByIdSede(id));
            return Ok(lista);
        }

        [HttpPost("InsertarSede")]
        public async Task<ActionResult<string>> InsertarSede([FromBody] Sede sede)
        {
            var mensaje = await Task.Run(() => dao.InsertSede(sede));
            return Ok(mensaje);
        }

        //[HttpPut("ActualizarSede")]
        //public async Task<ActionResult<string>> ActualizarSede([FromBody] Sede sede)
        //{
        //    var mensaje = await Task.Run(() => dao.UpdateSede(sede));
        //    return Ok(mensaje);
        //}

        //[HttpDelete("EliminarSede/{id}")]
        //public async Task<ActionResult<string>> EliminarSede(string id)
        //{
        //    var mensaje = await Task.Run(() => dao.DeleteSede(id));
        //    return Ok(mensaje);
        //}
    }
}
