using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW.Models;
using ProyectoFinalDSW.Repositorio.DAO;
using ProyectoFinalDSW.Repositorio.Interfaces;

namespace ProyectoFinalDSW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly usuarioDAO dao = new();
        private readonly IUsuario _usuario;

        public UsuarioController(IUsuario repo)
        {
            _usuario = repo;
        }

        [HttpGet("ListarUsuarios")]
        public async Task<ActionResult<List<Usuario>>> ListarUsuarios()
        {
            var lista = await Task.Run(() => dao.GetAllUsuario());
            return Ok(lista);
        }

        [HttpGet("ObtenerUsuario/{id}")]
        public async Task<ActionResult<Usuario>> ObtenerUsuario(string id)
        {
            var lista = await Task.Run(() => dao.GetByIdUsuario(id));
            return Ok(lista);
        }

        [HttpPost("InsertarUsuario")]
        public async Task<ActionResult<string>> InsertarUsuario([FromBody] Usuario usuario)
        {
            var mensaje = await Task.Run(() => dao.InsertUsuario(usuario));
            return Ok(mensaje);
        }

        [HttpPut("ActualizarUsuario")]
        public async Task<ActionResult<string>> ActualizarUsuario([FromBody] Usuario usuario)
        {
            var mensaje = await Task.Run(() => dao.UpdateUsuario(usuario));
            return Ok(mensaje);
        }

        [HttpDelete("EliminarUsuario/{id}")]
        public async Task<ActionResult<string>> EliminarUsuario(string id)
        {
            var mensaje = await Task.Run(() => dao.DeleteUsuario(id));
            return Ok(mensaje);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest credentials)
        {
            if (string.IsNullOrWhiteSpace(credentials.Username) || string.IsNullOrWhiteSpace(credentials.Contrasena))
                return BadRequest("Username y contraseña son requeridos.");

            var user = _usuario.ValidarUsuario(credentials.Username, credentials.Contrasena);

            if (user == null)
                return Unauthorized("Credenciales incorrectas.");

            string TipoUsuario = user.TipoUsuario;
            var response = new
            {
                user.IdUsuario,
                user.Correo,
                TipoUsuario
            };

            return Ok(response);
        }
        public class LoginRequest
        {
            public string Username { get; set; }
            public string Contrasena { get; set; }
        }
    }
}
