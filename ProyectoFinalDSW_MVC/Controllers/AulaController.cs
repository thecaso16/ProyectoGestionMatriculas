using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Net.Http;
using System.Text;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class AulaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

       
        private async Task CargarCombos()
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl);

            // Sedes
            var sedeResp = await client.GetAsync("Sede/ListarSedes");
            if (sedeResp.IsSuccessStatusCode)
            {
                var json = await sedeResp.Content.ReadAsStringAsync();
                var sedes = JsonConvert.DeserializeObject<List<Sede>>(json);
                ViewBag.Sedes = new SelectList(sedes, "IdSede", "Nombre");
            }

            // Campus
            var campusResp = await client.GetAsync("Campus/ListarCampuss");
            if (campusResp.IsSuccessStatusCode)
            {
                var json = await campusResp.Content.ReadAsStringAsync();
                var campus = JsonConvert.DeserializeObject<List<Campus>>(json);
                ViewBag.Campus = new SelectList(campus, "IdCampus", "Nombre");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Aula> aulas = new List<Aula>();

            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");
            var response = await client.GetAsync("ListarAulas");

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                aulas = JsonConvert.DeserializeObject<List<Aula>>(json);
            }

            return View(aulas);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombos();
            return View(new Aula());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Aula aula)
        {
            string mensaje;
            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");
            StringContent content = new StringContent(JsonConvert.SerializeObject(aula), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("InsertarAula", content);
            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                mensaje = "Aula creada exitosamente.";
            else
                mensaje = "Error al crear el aula: " + result;

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Listar");

            Aula aula = null;
            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");
            var response = await client.GetAsync($"ObtenerAula/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                aula = JsonConvert.DeserializeObject<Aula>(json);
            }

            await CargarCombos();
            return View(aula);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Aula aula)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombos(); 
                return View(aula);
            }

            string mensaje;

            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");

       
            aula.Sede = null;
            aula.Campus = null;

            StringContent content = new StringContent(JsonConvert.SerializeObject(aula), Encoding.UTF8, "application/json");

            var response = await client.PutAsync("ActualizarAula", content);
            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                mensaje = "Aula actualizada exitosamente.";
            else
                mensaje = "Error al actualizar el aula: " + result;

            TempData["mensaje"] = mensaje; 
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Aula aula = null;
            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");
            var response = await client.GetAsync($"ObtenerAula/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                aula = JsonConvert.DeserializeObject<Aula>(json);
            }

            return View(aula);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje;

            using var client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl + "Aula/");
            var response = await client.DeleteAsync($"EliminarAula/{id}");

            if (response.IsSuccessStatusCode)
                mensaje = "Aula eliminada correctamente.";
            else
                mensaje = "Error al eliminar el aula.";

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
