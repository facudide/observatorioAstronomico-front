using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.ManejadorErroresAPI;
using StellarMinds_Cliente.Models.Equipos;
using System.Net.Http.Headers;
using System.Text;

namespace StellarMinds_Cliente.Controllers
{
    public class OcularController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public OcularController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"] + "Ocular/";
        }
        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Create(OcularAltaModel ocular)
        {
            if (!ModelState.IsValid)
                return View(ocular);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase, VerboHttp.POST, ocular, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Ocular creado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            }
            else
            {
                ViewBag.msg= ManejadorErroresApi.ObtenerMensajeError(respuesta);
            return View(ocular);
            }

        }

        [HttpGet]
        [SoloAdminFilter]
        public IActionResult Edit(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + id, VerboHttp.GET, null, ObtenerToken());
            if (respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                OcularEditModel ocular = JsonConvert.DeserializeObject<OcularEditModel>(json);
                return View(ocular);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(new OcularEditModel());
            }
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Edit(int id, OcularEditModel ocular)
        {
            if (!ModelState.IsValid)
                return View(ocular);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + id, VerboHttp.PUT, ocular, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Ocular editado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(ocular);
            }
        }
    }
}
