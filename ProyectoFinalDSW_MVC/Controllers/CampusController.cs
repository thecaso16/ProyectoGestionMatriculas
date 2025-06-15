using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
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
            List<Campus> campuss = new List<Campus>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                HttpResponseMessage response = await client.GetAsync("ListarCampuss");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    campuss = JsonConvert.DeserializeObject<List<Campus>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => campuss)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {

            List<SelectListItem> sedes = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7198/api/Sede/");
                HttpResponseMessage response = await client.GetAsync("ListarSedes");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaSede = JsonConvert.DeserializeObject<List<Sede>>(apiResponse);

                    sedes = listaSede.Select(c => new SelectListItem
                    {
                        Value = c.IdSede.ToString(),
                        Text = c.Nombre
                    }).ToList();
                }
            }
            ViewBag.Sedes = sedes;

            return View(await Task.Run(() => new Campus()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Campus campus)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(campus), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarCampus", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Campus creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la campus: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Campus reg = new Campus();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCampus/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Campus>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Campus campus)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(campus), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarCampus", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Campus actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la campus: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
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

            return View(await Task.Run(() => campus));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Campus/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarCampus/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Campus eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la campus.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
