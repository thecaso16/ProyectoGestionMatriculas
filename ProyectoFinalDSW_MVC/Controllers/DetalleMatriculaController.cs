using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Net.Http;
using System.Text;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class DetalleMatriculaController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";


        private async Task<List<T>> ObtenerListaAsync<T>(string controlador, string metodo)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + controlador + "/") };
            var resp = await client.GetAsync(metodo);
            if (!resp.IsSuccessStatusCode) return new();
            string json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<T>>(json)!;
        }


        private async Task CargarCombosAsync(string? idMatriculaSeleccionada = null, string? idAsignacionSeleccionada = null)
        {
            var mats = await ObtenerListaAsync<Matricula>("Matricula", "ListarMatriculas");
            ViewBag.MatriculaItems = mats.Select(m => new SelectListItem
            {
                Text = m.IdMatricula!,
                Value = m.IdMatricula!,
                Selected = (m.IdMatricula == idMatriculaSeleccionada)
            }).ToList();

            var asigs = await ObtenerListaAsync<Asignacion>("Asignacion", "ListarAsignacions");
            ViewBag.AsignacionItems = asigs.Select(a => new SelectListItem
            {
                Text = a.IdAsignacion!,
                Value = a.IdAsignacion!,
                Selected = (a.IdAsignacion == idAsignacionSeleccionada)
            }).ToList();
        }


        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var detalles = await ObtenerListaAsync<DetalleMatricula>("DetalleMatricula", "ListarDetalleMatriculas");
            return View(detalles);
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombosAsync();
            return View(new DetalleMatricula());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(DetalleMatricula detalle)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return View(detalle);
            }

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "DetalleMatricula/") };
            var content = new StringContent(JsonConvert.SerializeObject(detalle), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync("InsertarDetalleMatricula", content);

            TempData["mensaje"] = resp.IsSuccessStatusCode
                ? "Detalle de matrícula creado correctamente."
                : "Error: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            DetalleMatricula? det = null;
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "DetalleMatricula/") };
            var resp = await client.GetAsync($"ObtenerDetalleMatricula/{id}");
            if (resp.IsSuccessStatusCode)
                det = JsonConvert.DeserializeObject<DetalleMatricula>(await resp.Content.ReadAsStringAsync());

            if (det == null) return RedirectToAction("Listar");

            await CargarCombosAsync(det.IdMatricula, det.IdAsignacion);
            return View(det);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(DetalleMatricula detalle)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(detalle.IdMatricula, detalle.IdAsignacion);
                return View(detalle);
            }

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "DetalleMatricula/") };
            var content = new StringContent(JsonConvert.SerializeObject(detalle), Encoding.UTF8, "application/json");
            var resp = await client.PutAsync("ActualizarDetalleMatricula", content);

            TempData["mensaje"] = resp.IsSuccessStatusCode
                ? "Detalle de matrícula actualizado correctamente."
                : "Error: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Listar");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "DetalleMatricula/") };
            var resp = await client.DeleteAsync($"EliminarDetalleMatricula/{id}");

            TempData["mensaje"] = resp.IsSuccessStatusCode
                ? "Detalle de matrícula retirado correctamente."
                : "Error al retirar el detalle: " + await resp.Content.ReadAsStringAsync();

            return RedirectToAction("Listar");
        }



        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            DetalleMatricula? detalle = null;
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl + "DetalleMatricula/") };
            var resp = await client.GetAsync($"ObtenerDetalleMatricula/{id}");

            if (resp.IsSuccessStatusCode)
                detalle = JsonConvert.DeserializeObject<DetalleMatricula>(await resp.Content.ReadAsStringAsync());

            if (detalle == null) return RedirectToAction("Listar");

            return View("Detalle", detalle);
        }
    }
}
