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

            return View(await Task.Run(() => ciclos)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Ciclo()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Ciclo ciclo)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(ciclo), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarCiclo", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Ciclo creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la ciclo: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Ciclo reg = new Ciclo();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCiclo/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Ciclo>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Ciclo ciclo)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(ciclo), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarCiclo", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Ciclo actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la ciclo: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Ciclo ciclo = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                var response = await client.GetAsync($"ObtenerCiclo/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    ciclo = JsonConvert.DeserializeObject<Ciclo>(apiResponse);
                }
            }

            return View(await Task.Run(() => ciclo));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Ciclo/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarCiclo/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Ciclo eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la ciclo.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
