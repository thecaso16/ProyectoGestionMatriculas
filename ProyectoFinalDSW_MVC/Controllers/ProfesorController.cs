using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class ProfesorController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Profesor> profesors = new List<Profesor>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                HttpResponseMessage response = await client.GetAsync("ListarProfesors");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    profesors = JsonConvert.DeserializeObject<List<Profesor>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => profesors)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Profesor()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Profesor profesor)
        {
            string mensaje = "";

            if (profesor.FechaContratacion != null)
            {
                profesor.FechaContratacion= DateTime.Parse(profesor.FechaContratacion.ToString()).ToString("dd/MM/yyyy");
            }

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(profesor), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarProfesor", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Profesor creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la profesor: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

            Profesor reg = new Profesor();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                HttpResponseMessage response = await client.GetAsync($"ObtenerProfesor/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Profesor>(apiResponse);
                }
            }

            return View(await Task.Run(() => reg));
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Profesor profesor)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(profesor), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PutAsync("ActualizarProfesor", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Profesor actualizada exitosamente.";
                }
                else
                {
                    mensaje = "Error al actualizar la profesor: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Profesor profesor = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                var response = await client.GetAsync($"ObtenerProfesor/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    profesor = JsonConvert.DeserializeObject<Profesor>(apiResponse);
                }
            }

            return View(await Task.Run(() => profesor));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(string id)
        {
            string mensaje = "";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Profesor/");
                HttpResponseMessage response = await client.DeleteAsync($"EliminarProfesor/{id}");

                if (response.IsSuccessStatusCode)
                {
                    mensaje = "Profesor eliminada correctamente.";
                }
                else
                {
                    mensaje = "Error al eliminar la profesor.";
                }
            }

            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }
    }
}
