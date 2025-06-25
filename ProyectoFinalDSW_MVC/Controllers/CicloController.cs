using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class CicloController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Ciclo> ciclos = new List<Ciclo>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.GetAsync("ListarCiclos");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ciclos = JsonConvert.DeserializeObject<List<Ciclo>>(apiResponse).ToList();
                }
            }

            return View(ciclos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Ciclo());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Ciclo ciclo)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(ciclo), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("InsertarCiclo", content);
                string apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["mensaje"] = "Ciclo creado exitosamente.";
                }
                else
                {
                    TempData["mensaje"] = "Error al crear el ciclo: " + apiResponse;
                }
            }

            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Ciclo ciclo = new Ciclo();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCiclo/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ciclo = JsonConvert.DeserializeObject<Ciclo>(apiResponse);
                }
            }

            return View(ciclo);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Ciclo ciclo)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(ciclo), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarCiclo", content);
                string apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    TempData["mensaje"] = "Ciclo actualizado exitosamente.";
                }
                else
                {
                    TempData["mensaje"] = "Error al actualizar el ciclo: " + apiResponse;
                }
            }

            return RedirectToAction("Listar");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarCiclo/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["mensaje"] = "Ciclo eliminado correctamente.";
                }
                else
                {
                    TempData["mensaje"] = "Error al eliminar el ciclo.";
                }
            }

            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Ciclo ciclo = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCiclo/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ciclo = JsonConvert.DeserializeObject<Ciclo>(apiResponse);
                }
            }

            return View(ciclo);
        }
    }
}
