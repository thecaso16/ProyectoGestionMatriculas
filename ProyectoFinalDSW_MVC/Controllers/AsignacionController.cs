using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Text;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class AsignacionController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        private async Task<List<T>> ObtenerLista<T>(string controlador, string metodo)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + controlador + "/") };
            var response = await client.GetAsync(metodo);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<T>>(json)!;
            }
            return new List<T>();
        }

        private async Task CargarCombosAsync()
        {
            ViewBag.Cursos = (await ObtenerLista<Curso>("Curso", "ListarCursos"))
                .Select(c => new SelectListItem { Value = c.IdCurso, Text = c.Nombre }).ToList();

            ViewBag.Profesores = (await ObtenerLista<Profesor>("Profesor", "ListarProfesors"))
                .Select(p => new SelectListItem { Value = p.IdProfesor, Text = $"{p.Nombre} {p.Apellido}" }).ToList();

            ViewBag.Aulas = (await ObtenerLista<Aula>("Aula", "ListarAulas"))
                .Select(a => new SelectListItem { Value = a.IdAula, Text = a.IdAula }).ToList();

            ViewBag.Ciclos = (await ObtenerLista<Ciclo>("Ciclo", "ListarCiclos"))
                .Select(c => new SelectListItem { Value = c.IdCiclo.ToString(), Text = $"Ciclo {c.IdCiclo}" }).ToList();

            ViewBag.Carreras = (await ObtenerLista<Carrera>("Carrera", "ListarCarreras"))
                .Select(c => new SelectListItem { Value = c.IdCarrera, Text = c.Nombre }).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var asignaciones = await ObtenerLista<Asignacion>("Asignacion", "ListarAsignacions");
            return View(asignaciones);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombosAsync();
            return View(new Asignacion());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Asignacion asignacion)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return View(asignacion);
            }

            asignacion.Curso = new Curso { IdCurso = asignacion.IdCurso! };
            asignacion.Profesor = new Profesor { IdProfesor = asignacion.IdProfesor! };
            asignacion.Aula = new Aula { IdAula = asignacion.IdAula! };
            asignacion.Ciclo = new Ciclo { IdCiclo = asignacion.IdCiclo };
            asignacion.Carrera = new Carrera { IdCarrera = asignacion.IdCarrera! };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Asignacion/") };
            var content = new StringContent(JsonConvert.SerializeObject(asignacion), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("InsertarAsignacion", content);
            string resultado = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode && resultado.ToLower().Contains("creada"))
            {
                return RedirectToAction("Listar");
            }

            await CargarCombosAsync();
            ViewBag.mensaje = $"Error al crear la asignación: {resultado}";
            return View(asignacion);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Listar");

            var asignacion = await ObtenerAsignacionPorId(id);
            if (asignacion == null)
                return RedirectToAction("Listar");


            asignacion.IdCurso = asignacion.Curso?.IdCurso;
            asignacion.IdProfesor = asignacion.Profesor?.IdProfesor;
            asignacion.IdAula = asignacion.Aula?.IdAula;
            asignacion.IdCiclo = asignacion.Ciclo?.IdCiclo ?? 0;
            asignacion.IdCarrera = asignacion.Carrera?.IdCarrera;

            await CargarCombosAsync();
            return View(asignacion);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Asignacion asignacion)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return View(asignacion);
            }

            asignacion.Curso = new Curso { IdCurso = asignacion.IdCurso! };
            asignacion.Profesor = new Profesor { IdProfesor = asignacion.IdProfesor! };
            asignacion.Aula = new Aula { IdAula = asignacion.IdAula! };
            asignacion.Ciclo = new Ciclo { IdCiclo = asignacion.IdCiclo };
            asignacion.Carrera = new Carrera { IdCarrera = asignacion.IdCarrera! };

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Asignacion/") };
            var content = new StringContent(JsonConvert.SerializeObject(asignacion), Encoding.UTF8, "application/json");
            var response = await client.PutAsync("ActualizarAsignacion", content);
            string resultado = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode && resultado.ToLower().Contains("actualizada"))
            {
                return RedirectToAction("Listar");
            }

            TempData["mensaje"] = $"Error al actualizar la asignación: {resultado}";

            await CargarCombosAsync();
            return View(asignacion);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            var asignacion = await ObtenerAsignacionPorId(id);
            if (asignacion == null)
                return RedirectToAction("Listar");

            return View(asignacion);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Asignacion/") };
            var response = await client.DeleteAsync($"EliminarAsignacion/{id}");

            TempData["mensaje"] = response.IsSuccessStatusCode
                ? "Asignación eliminada correctamente."
                : "Error al eliminar la asignación.";

            return RedirectToAction("Listar");
        }

        private async Task<Asignacion?> ObtenerAsignacionPorId(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "Asignacion/") };
            var response = await client.GetAsync($"ObtenerAsignacion/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Asignacion>(json);
        }
    }
}
