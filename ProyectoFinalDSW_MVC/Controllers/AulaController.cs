using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class AulaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Aula> aulas = new List<Aula>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                HttpResponseMessage response = await client.GetAsync("ListarAulas");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    aulas = JsonConvert.DeserializeObject<List<Aula>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => aulas)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Aula()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Aula aula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(aula), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarAula", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Aula creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la aula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Aula reg = new Aula();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerAula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Aula>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Aula aula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(aula), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarAula", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Aula actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la aula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Aula aula = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                var response = await client.GetAsync($"ObtenerAula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    aula = JsonConvert.DeserializeObject<Aula>(apiResponse);
                }
            }

            return View(await Task.Run(() => aula));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Aula/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarAula/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Aula eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la aula.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
