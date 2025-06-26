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
    public class EstudianteController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Estudiante> estudiantes = new List<Estudiante>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                HttpResponseMessage response = await client.GetAsync("ListarEstudiantes");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    estudiantes = JsonConvert.DeserializeObject<List<Estudiante>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => estudiantes));
        }

        public async Task<IActionResult> Crear()
        {
            List<SelectListItem> carreras = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7198/api/Carrera/");
                HttpResponseMessage response = await client.GetAsync("ListarCarreras");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaCarreras = JsonConvert.DeserializeObject<List<Carrera>>(apiResponse);

                    carreras = listaCarreras.Select(c => new SelectListItem
                    {
                        Value = c.IdCarrera.ToString(),
                        Text = c.Nombre
                    }).ToList();
                }
            }

            List<SelectListItem> ciclos = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7198/api/Ciclo/");
                HttpResponseMessage response = await client.GetAsync("ListarCiclos");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaCiclos = JsonConvert.DeserializeObject<List<Ciclo>>(apiResponse);

                    ciclos = listaCiclos.Select(c => new SelectListItem
                    {
                        Value = c.IdCiclo.ToString(),
                        Text = c.NumCiclo
                    }).ToList();
                }
            }

            ViewBag.Carreras = carreras;
            ViewBag.Ciclos = ciclos;

            return View(new Estudiante());

        }

        [HttpPost]
        public async Task<IActionResult> Crear(Estudiante estudiante)
        {
            string mensaje = "";

            if (estudiante.FechaNacimiento != null)
            {
                estudiante.FechaNacimiento = DateTime.Parse(estudiante.FechaNacimiento.ToString()).ToString("dd/MM/yyyy");
            }

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(estudiante), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarEstudiante", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Estudiante creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la estudiante: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            List<SelectListItem> carreras = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7198/api/Carrera/");
                HttpResponseMessage response = await client.GetAsync("ListarCarreras");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaCarreras = JsonConvert.DeserializeObject<List<Carrera>>(apiResponse);

                    carreras = listaCarreras.Select(c => new SelectListItem
                    {
                        Value = c.IdCarrera.ToString(),
                        Text = c.Nombre
                    }).ToList();
                }
            }

            List<SelectListItem> ciclos = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7198/api/Ciclo/");
                HttpResponseMessage response = await client.GetAsync("ListarCiclos");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var listaCiclos = JsonConvert.DeserializeObject<List<Ciclo>>(apiResponse);

                    ciclos = listaCiclos.Select(c => new SelectListItem
                    {
                        Value = c.IdCiclo.ToString(),
                        Text = c.NumCiclo
                    }).ToList();
                }
            }

            ViewBag.Carreras = carreras;
            ViewBag.Ciclos = ciclos;



            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Estudiante reg = new Estudiante();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerEstudiante/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Estudiante>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }
        [HttpPost]
        public async Task<IActionResult> Editar(Estudiante estudiante)
        {
            string mensaje = "";

            if (estudiante == null || string.IsNullOrEmpty(estudiante.IdEstudiante))
            {
                ViewBag.mensaje = "Id de estudiante inválido.";
                return RedirectToAction("Listar");
            }


            if (estudiante.FechaNacimiento != null)
            {
                estudiante.FechaNacimiento = DateTime.Parse(estudiante.FechaNacimiento.ToString()).ToString("dd/MM/yyyy");
            }

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(estudiante), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarEstudiante", content);
                string apiResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Estudiante actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la estudiante: " + apiResponse;
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }



        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Estudiante estudiante = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                var response = await client.GetAsync($"ObtenerEstudiante/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    estudiante = JsonConvert.DeserializeObject<Estudiante>(apiResponse);
                }
            }

            if (!string.IsNullOrEmpty(estudiante?.Carrera?.IdCarrera))
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl + "Carrera/");
                    var response = await client.GetAsync($"ObtenerCarrera/{estudiante.Carrera.IdCarrera}");
                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        estudiante.Carrera = JsonConvert.DeserializeObject<Carrera>(apiResponse);
                    }
                }
            }

            return View(await Task.Run(() => estudiante));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.mensaje = "Id inválido para eliminar.";
                return RedirectToAction("Listar");
            }

            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Estudiante/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarEstudiante/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Estudiante eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la estudiante.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
