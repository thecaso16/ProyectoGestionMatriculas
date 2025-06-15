using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class MatriculaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Matricula> matriculas = new List<Matricula>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                HttpResponseMessage response = await client.GetAsync("ListarMatriculas");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    matriculas = JsonConvert.DeserializeObject<List<Matricula>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => matriculas)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Matricula()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Matricula matricula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(matricula), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarMatricula", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Matricula creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la matricula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Matricula reg = new Matricula();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerMatricula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Matricula>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Matricula matricula)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(matricula), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarMatricula", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Matricula actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la matricula: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Matricula matricula = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                var response = await client.GetAsync($"ObtenerMatricula/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    matricula = JsonConvert.DeserializeObject<Matricula>(apiResponse);
                }
            }

            return View(await Task.Run(() => matricula));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Matricula/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarMatricula/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Matricula eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la matricula.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
