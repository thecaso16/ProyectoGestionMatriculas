using Microsoft.AspNetCore.Mvc;
using ProyectoFinalDSW_MVC.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginRequest login)
        {
            if (!ModelState.IsValid)
                return View(login);

            var httpClient = _httpClientFactory.CreateClient();
            var json = JsonSerializer.Serialize(login);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://localhost:7198/api/usuario/login", content); 

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                var usuario = JsonSerializer.Deserialize<Usuario>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Guardar en sesión
                HttpContext.Session.SetString("IdUsuario", usuario!.IdUsuario);
                HttpContext.Session.SetString("Correo", usuario.Correo);
                HttpContext.Session.SetString("TipoUsuario", usuario.TipoUsuario);

                return RedirectToAction("Dashboard", usuario.TipoUsuario);
            }

            ViewBag.Error = "Credenciales inválidas.";
            return View();
        }

        [HttpGet]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear(); // Elimina toda la sesión
            return RedirectToAction("Index", "Login");
        }
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            HttpContext.Session.Clear();
            return View();
        }
    }
}
