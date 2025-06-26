using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class CampusController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Campus> campuss = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var response = await client.GetAsync("ListarCampuss");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    campuss = JsonConvert.DeserializeObject<List<Campus>>(apiResponse);
                }
            }

            return View(campuss);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarSedes();
            return View(new Campus());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Campus campus)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var content = new StringContent(JsonConvert.SerializeObject(campus), Encoding.UTF8, "application/json");

                var response = await client.PostAsync("InsertarCampus", content);
                string apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Campus creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la campus: " + apiResponse;
                    await CargarSedes();
                    ViewBag.mensaje = mensaje;
                    return View(campus);
                }
            }

            TempData["mensaje"] = mensaje;
            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Campus reg = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var response = await client.GetAsync($"ObtenerCampus/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Campus>(apiResponse);
                }
            }

            await CargarSedes();
            return View(reg);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Campus campus)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var content = new StringContent(JsonConvert.SerializeObject(campus), Encoding.UTF8, "application/json");

                var response = await client.PutAsync("ActualizarCampus", content);
                string apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Campus actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la campus: " + apiResponse;
                    await CargarSedes();
                    ViewBag.mensaje = mensaje;
                    return View(campus);
                }
            }

            TempData["mensaje"] = mensaje;
            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Campus campus = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var response = await client.GetAsync($"ObtenerCampus/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    campus = JsonConvert.DeserializeObject<Campus>(apiResponse);
                }
            }

            return View(campus);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                var response = await client.DeleteAsync($"EliminarCampus/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Campus eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la campus.";
                }
            }

            TempData["mensaje"] = mensaje;
            return RedirectToAction("Listar");
        }


        private async Task CargarSedes()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Sede/");
                var response = await client.GetAsync("ListarSedes");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaSede = JsonConvert.DeserializeObject<List<Sede>>(apiResponse);

                    ViewBag.Sedes = listaSede.Select(s => new SelectListItem
                    {
                        Value = s.IdSede,
                        Text = s.Nombre
                    }).ToList();
                }
            }
        }
    }
}
