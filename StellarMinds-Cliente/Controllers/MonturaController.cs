using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.Models.Equipos;
using StellarMinds_Cliente.ManejadorErroresAPI;
using System.Net.Http.Headers;
using System.Text;

namespace StellarMinds_Cliente.Controllers
{
    public class MonturaController : Controller
    {                             // .http://obligatoriop3.somee.com/api/
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public MonturaController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"] + "Montura/";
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
        public IActionResult Create(MonturaAltaModel montura)
        {
            if (!ModelState.IsValid)
                return View(montura);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase, VerboHttp.POST, montura, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Montura creada exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
            return View(montura);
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
                MonturaEditModel montura = JsonConvert.DeserializeObject<MonturaEditModel>(json);
                return View(montura);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(new MonturaEditModel());
            }
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Edit(int id, MonturaEditModel montura)
        {
            if (!ModelState.IsValid)
                return View(montura);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + id, VerboHttp.PUT, montura, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Montura editada exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            } else {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(montura);
            }
        }
    }
}
