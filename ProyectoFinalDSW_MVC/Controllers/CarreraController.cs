using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class CarreraController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Carrera> carreras = new List<Carrera>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                HttpResponseMessage response = await client.GetAsync("ListarCarreras");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    carreras = JsonConvert.DeserializeObject<List<Carrera>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => carreras)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Carrera()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Carrera carrera)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(carrera), Encoding.UTF8, "application/json");
                
                HttpResponseMessage reponse = await client.PostAsync("InsertarCarrera", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Carrera creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la carrera: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Carrera reg = new Carrera();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCarrera/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Carrera>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Carrera carrera)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(carrera), Encoding.UTF8, "application/json");

                HttpResponseMessage response =  await client.PutAsync("ActualizarCarrera", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Carrera actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la carrera: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Carrera carrera = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                var response = await client.GetAsync($"ObtenerCarrera/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    carrera = JsonConvert.DeserializeObject<Carrera>(apiResponse);
                }
            }

            return View(await Task.Run(() => carrera));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarCarrera/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Carrera eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la carrera.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
