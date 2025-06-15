using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProyectoFinalDSW_MVC.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalDSW_MVC.Controllers
{
    public class SedeController : Controller
    {
        private readonly string baseUrl = "https://localhost:7198/api/";

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Sede> sedes = new List<Sede>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Sede/");
                HttpResponseMessage response = await client.GetAsync("ListarSedes");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    sedes = JsonConvert.DeserializeObject<List<Sede>>(apiResponse).ToList();
                }
            }

            return View(await Task.Run(() => sedes)); // Devuelves el resultado como JSON para consumirlo en el AdminController
        }

        public async Task<IActionResult> Crear()
        {
            return View(await Task.Run(() => new Sede()));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Sede sede)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Sede/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(sede), Encoding.UTF8, "application/json");

                HttpResponseMessage reponse = await client.PostAsync("InsertarSede", content);
                string apiResponse = await reponse.Content.ReadAsStringAsync();
                if (reponse.IsSuccessStatusCode)
                {
                    mensaje = "Sede creada exitosamente.";
                }
                else
                {
                    mensaje = "Error al crear la sede: " + apiResponse;
                }
            }
            ViewBag.mensaje = mensaje;
            return RedirectToAction("Listar");
        }

        //public async Task<IActionResult> Editar(string id)
        //{
        //    if (string.IsNullOrEmpty(id)) return RedirectToAction("Listar");

        //    Sede reg = new Sede();
        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri(baseUrl + "Sede/");
        //        HttpResponseMessage response = await client.GetAsync($"ObtenerSede/{id}");
        //        if (response.IsSuccessStatusCode)
        //        {
        //            string apiResponse = await response.Content.ReadAsStringAsync();
        //            reg = JsonConvert.DeserializeObject<Sede>(apiResponse);
        //        }
        //    }

        //    return View(await Task.Run(() => reg));
        //}

        //[HttpPost]
        //public async Task<IActionResult> Editar(Sede sede)
        //{
        //    string mensaje = "";
        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri(baseUrl + "Sede/");
        //        StringContent content = new StringContent(JsonConvert.SerializeObject(sede), Encoding.UTF8, "application/json");

        //        HttpResponseMessage response = await client.PutAsync("ActualizarSede", content);
        //        string apiResponse = await response.Content.ReadAsStringAsync();
        //        if (response.IsSuccessStatusCode)
        //        {
        //            mensaje = "Sede actualizada exitosamente.";
        //        }
        //        else
        //        {
        //            mensaje = "Error al actualizar la sede: " + apiResponse;
        //        }
        //    }
        //    ViewBag.mensaje = mensaje;
        //    return RedirectToAction("Listar");
        //}


        [HttpGet]
        public async Task<IActionResult> Obtener(string id)
        {
            Sede sede = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl + "Sede/");
                var response = await client.GetAsync($"ObtenerSede/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    sede = JsonConvert.DeserializeObject<Sede>(apiResponse);
                }
            }

            return View(await Task.Run(() => sede));
        }

        //[HttpPost]
        //public async Task<IActionResult> Eliminar(string id)
        //{
        //    string mensaje = "";

        //    using (var client = new HttpClient())
        //    {
        //        client.BaseAddress = new Uri(baseUrl + "Sede/");
        //        HttpResponseMessage response = await client.DeleteAsync($"EliminarSede/{id}");

        //        if (response.IsSuccessStatusCode)
        //        {
        //            mensaje = "Sede eliminada correctamente.";
        //        }
        //        else
        //        {
        //            mensaje = "Error al eliminar la sede.";
        //        }
        //    }

        //    ViewBag.mensaje = mensaje;
        //    return RedirectToAction("Listar");
        //}
    }
}
