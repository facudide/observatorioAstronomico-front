using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.Models.Equipos;
using System.Net.Http.Headers;
using System.Text;
using StellarMinds_Cliente.ManejadorErroresAPI;

namespace StellarMinds_Cliente.Controllers
{
    public class CamaraController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public CamaraController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"] + "Camara/";
        }

        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }


        [SoloAdminFilter]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Create(CamaraAltaModel camara)
        {
            if (!ModelState.IsValid)
                return View(camara);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase, VerboHttp.POST, camara, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Cámara creada exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            }
            else
            {
            ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
            return View(camara);
            }
        }

        [HttpGet]
        [SoloAdminFilter]
        public IActionResult Edit(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + id,
                VerboHttp.GET,
                null,
                ObtenerToken()
            );

            if (respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                CamaraEditModel camara = JsonConvert.DeserializeObject<CamaraEditModel>(json);
                return View(camara);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(new CamaraEditModel());
            }
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Edit(int id, CamaraEditModel camara)
        {
            if (!ModelState.IsValid)
                return View(camara);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + id, VerboHttp.PUT, camara, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Cámara editada exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Administrador");
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(camara);
            }
        }
    }
}
