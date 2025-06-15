using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class DetalleMatriculaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<DetalleMatricula> detalleMatriculas = new List<DetalleMatricula>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                HttpResponseMessage response = await client.GetAsync("ListarDetalleMatriculas");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    detalleMatriculas = JsonConvert.DeserializeObject<List<DetalleMatricula>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => detalleMatriculas)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new DetalleMatricula()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(DetalleMatricula detalleMatricula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(detalleMatricula), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarDetalleMatricula", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "DetalleMatricula creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la detalleMatricula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            DetalleMatricula reg = new DetalleMatricula();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerDetalleMatricula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<DetalleMatricula>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(DetalleMatricula detalleMatricula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(detalleMatricula), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarDetalleMatricula", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "DetalleMatricula actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la detalleMatricula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            DetalleMatricula detalleMatricula = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                var response = await client.GetAsync($"ObtenerDetalleMatricula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    detalleMatricula = JsonConvert.DeserializeObject<DetalleMatricula>(apiResponse);
                }
            }

            return View(await Task.Run(() => detalleMatricula));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "DetalleMatricula/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarDetalleMatricula/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "DetalleMatricula eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la detalleMatricula.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
