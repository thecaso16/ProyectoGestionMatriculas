using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Net.Http;
using System.Text;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class MatriculaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";


        private async Task<List<T>> ObtenerListaAsync<T>(string controlador, string metodo)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + controlador + "/") };
            var resp = await client.GetAsync(metodo);
            if (!resp.IsSuccessStatusCode) return new();
            return JsonConvert.DeserializeObject<List<T>>(await resp.Content.ReadAsStringAsync())!;
        }


        private async Task CargarCombosAsync(string? idEstudianteSeleccionado = null, int? idCicloSeleccionado = null)
        {
            var estudiantes = await ObtenerListaAsync<Estudiante>("Estudiante", "ListarEstudiantes");

            ViewBag.EstudianteItems = estudiantes
                .Select(e => new SelectListItem
                {
                    Value = e.IdEstudiante!.Trim(),
                    Text = $"{e.Nombre} {e.Apellido}",
                    Selected = (e.IdEstudiante!.Trim().Equals(idEstudianteSeleccionado?.Trim(), StringComparison.OrdinalIgnoreCase))
                }).ToList();

            var ciclos = await ObtenerListaAsync<Ciclo>("Ciclo", "ListarCiclos");

            ViewBag.CicloItems = ciclos
                .Select(c => new SelectListItem
                {
                    Value = c.IdCiclo.ToString(),
                    Text = $"Ciclo {c.IdCiclo}",
                    Selected = (c.IdCiclo == idCicloSeleccionado)
                }).ToList();
        }






        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var lista = await ObtenerListaAsync<Matricula>("Matricula", "ListarMatriculas");
            return View(lista);
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombosAsync();

            return View(new Matricula { FechaMatricula = DateTime.Today.ToString("yyyy-MM-dd") });
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Matricula matricula)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return View(matricula);
            }


            var payload = new
            {
                IdEstudiante = matricula.IdEstudiante,
                IdCiclo = matricula.IdCiclo,
                FechaMatricula = matricula.FechaMatricula
            };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("InsertarMatricula", content);

            if (resp.IsSuccessStatusCode)
            {
                TempData["mensaje"] = "Matrícula creada exitosamente.";
                return RedirectToAction("Listar");
            }

            ModelState.AddModelError("", "Error al crear la matrícula: " + await resp.Content.ReadAsStringAsync());
            await CargarCombosAsync();
            return View(matricula);
        }


        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Listar");

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var resp = await client.GetAsync($"ObtenerMatricula/{id}");
            if (!resp.IsSuccessStatusCode)
                return RedirectToAction("Listar");

            var matricula = JsonConvert.DeserializeObject<Matricula>(await resp.Content.ReadAsStringAsync());
            if (matricula == null)
                return RedirectToAction("Listar");


            Console.WriteLine("Estudiante recibido: " + matricula.IdEstudiante);

            await CargarCombosAsync(matricula.IdEstudiante, matricula.IdCiclo);
            return View(matricula);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var resp = await client.GetAsync($"ObtenerMatricula/{id}");
            if (!resp.IsSuccessStatusCode)
                return RedirectToAction("Listar");

            var matricula = JsonConvert.DeserializeObject<Matricula>(await resp.Content.ReadAsStringAsync());
            if (matricula == null)
                return RedirectToAction("Listar");

            return View("Detalles", matricula);
        }



        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Matricula matricula)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(matricula.IdEstudiante, matricula.IdCiclo);
                return View(matricula);
            }

            var payload = new
            {
                IdMatricula = matricula.IdMatricula,
                IdEstudiante = matricula.IdEstudiante,
                IdCiclo = matricula.IdCiclo,
                FechaMatricula = matricula.FechaMatricula
            };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("ActualizarMatricula", content);

            if (resp.IsSuccessStatusCode)
            {
                TempData["mensaje"] = "Matrícula actualizada exitosamente.";
                return RedirectToAction("Listar");
            }

            ModelState.AddModelError("", "Error al actualizar la matrícula: " + await resp.Content.ReadAsStringAsync());
            await CargarCombosAsync(matricula.IdEstudiante, matricula.IdCiclo);
            return View(matricula);
        }


        [HttpGet]
        public async Task<IActionResult> Detalles(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Listar");

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var resp = await client.GetAsync($"ObtenerMatricula/{id}");

            if (!resp.IsSuccessStatusCode)
                return RedirectToAction("Listar");

            var matricula = JsonConvert.DeserializeObject<Matricula>(await resp.Content.ReadAsStringAsync());
            if (matricula == null)
                return RedirectToAction("Listar");

            return View(matricula);
        }


        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Matricula/") };
            var resp = await client.DeleteAsync($"EliminarMatricula/{id}");
            TempData["mensaje"] = resp.IsSuccessStatusCode
                ? "Matrícula eliminada correctamente."
                : "Error al eliminar la matrícula.";
            return RedirectToAction("Listar");
        }
    }
}
