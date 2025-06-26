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
    public class CursoController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        private async Task<List<Carrera>> ObtenerCarrerasAsync()
        {
            List<Carrera> carreras = new();
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Carrera/") };
            HttpResponseMessage response = await client.GetAsync("ListarCarreras");
            if (response.IsSuccessStatusCode)
            {
                string apiResponse = await response.Content.ReadAsStringAsync();
                carreras = JsonConvert.DeserializeObject<List<Carrera>>(apiResponse);
            }
            return carreras;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Curso> cursos = new();
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            HttpResponseMessage response = await client.GetAsync("ListarCursos");
            if (response.IsSuccessStatusCode)
            {
                string apiResponse = await response.Content.ReadAsStringAsync();
                cursos = JsonConvert.DeserializeObject<List<Curso>>(apiResponse);
            }
            return View(cursos);
        }

        public async Task<IActionResult> Crear()
        {
            List<Carrera> carreras = new List<Carrera>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Carrera/");
                HttpResponseMessage response = await client.GetAsync("ListarCarreras");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    carreras = JsonConvert.DeserializeObject<List<Carrera>>(json)!;
                }
            }

            ViewBag.ListaCarreras = carreras.Select(c => new SelectListItem
            {
                Value = c.IdCarrera.ToString(),
                Text = c.Nombre
            }).ToList();

            return View(new Curso());
        }


        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Curso curso = new();
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            HttpResponseMessage response = await client.GetAsync($"ObtenerCurso/{id}");
            if (response.IsSuccessStatusCode)
            {
                string apiResponse = await response.Content.ReadAsStringAsync();
                curso = JsonConvert.DeserializeObject<Curso>(apiResponse);
                curso.IdCarrera = curso.Carrera?.IdCarrera;
            }

            ViewBag.Carreras = await ObtenerCarrerasAsync();
            return View(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Curso curso)
        {
            curso.Carrera = new Carrera { IdCarrera = curso.IdCarrera };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            StringContent content = new(JsonConvert.SerializeObject(curso), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PutAsync("ActualizarCurso", content);
            string apiResponse = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                TempData["mensaje"] = "Curso actualizado correctamente.";
            else
                TempData["mensaje"] = "Error al actualizar el curso: " + apiResponse;

            return RedirectToAction("Listar");
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Curso curso = null!;
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            HttpResponseMessage response = await client.GetAsync($"ObtenerCurso/{id}");
            if (response.IsSuccessStatusCode)
            {
                string apiResponse = await response.Content.ReadAsStringAsync();
                curso = JsonConvert.DeserializeObject<Curso>(apiResponse);
            }
            return View(curso);
        }
        [HttpPost]
        public async Task<IActionResult> Crear(Curso curso)
        {
            // Validamos el modelo
            if (!ModelState.IsValid)
            {
                var carreras = await ObtenerCarrerasAsync();
                ViewBag.ListaCarreras = carreras.Select(c => new SelectListItem
                {
                    Value = c.IdCarrera,
                    Text = c.Nombre
                }).ToList();

                return View(curso);
            }


            curso.Carrera = new Carrera { IdCarrera = curso.IdCarrera };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            StringContent content = new(JsonConvert.SerializeObject(curso), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("InsertarCurso", content);
            string apiResponse = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["mensaje"] = "Curso creado correctamente.";
                return RedirectToAction("Listar");
            }

            TempData["mensaje"] = "Error al crear el curso: " + apiResponse;


            var listaCarreras = await ObtenerCarrerasAsync();
            ViewBag.ListaCarreras = listaCarreras.Select(c => new SelectListItem
            {
                Value = c.IdCarrera,
                Text = c.Nombre
            }).ToList();

            return View(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Curso/") };
            HttpResponseMessage response = await client.DeleteAsync($"EliminarCurso/{id}");

            if (response.IsSuccessStatusCode)
                TempData["mensaje"] = "Curso eliminado correctamente.";
            else
                TempData["mensaje"] = "Error al eliminar el curso.";

            return RedirectToAction("Listar");
        }
    }
}
