using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class CursoController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Curso> cursos = new List<Curso>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                HttpResponseMessage response = await client.GetAsync("ListarCursos");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    cursos = JsonConvert.DeserializeObject<List<Curso>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => cursos)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Curso()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Curso curso)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(curso), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarCurso", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Curso creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la curso: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Curso reg = new Curso();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerCurso/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Curso>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Curso curso)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(curso), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarCurso", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Curso actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la curso: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Curso curso = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                var response = await client.GetAsync($"ObtenerCurso/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    curso = JsonConvert.DeserializeObject<Curso>(apiResponse);
                }
            }

            return View(await Task.Run(() => curso));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Curso/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarCurso/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Curso eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la curso.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
