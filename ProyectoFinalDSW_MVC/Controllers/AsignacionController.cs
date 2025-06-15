using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class AsignacionController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Asignacion> asignacions = new List<Asignacion>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                HttpResponseMessage response = await client.GetAsync("ListarAsignacions");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    asignacions = JsonConvert.DeserializeObject<List<Asignacion>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => asignacions)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Asignacion()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Asignacion asignacion)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(asignacion), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarAsignacion", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Asignacion creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la asignacion: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Asignacion reg = new Asignacion();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerAsignacion/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Asignacion>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Asignacion asignacion)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(asignacion), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarAsignacion", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Asignacion actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la asignacion: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Asignacion asignacion = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                var response = await client.GetAsync($"ObtenerAsignacion/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    asignacion = JsonConvert.DeserializeObject<Asignacion>(apiResponse);
                }
            }

            return View(await Task.Run(() => asignacion));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Asignacion/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarAsignacion/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Asignacion eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la asignacion.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
