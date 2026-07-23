using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.ManejadorErroresAPI;
using StellarMinds_Cliente.Models.Equipos;
using StellarMinds_Cliente.Models.Usuarios;
using System.Net.Http.Headers;
using System.Text;

namespace StellarMinds_Cliente.Controllers
{
    public class TelescopioController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public TelescopioController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"];
        }
        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }

        [AdminOCoordinadorFilter]
        public IActionResult Index()
        {
            HttpResponseMessage telescopios = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/telescopios", VerboHttp.GET, null, ObtenerToken());
            if (telescopios.IsSuccessStatusCode)
            {
                string json = telescopios.Content.ReadAsStringAsync().Result;
                IEnumerable<TelescopioModel> listaTelescopios = JsonConvert.DeserializeObject<IEnumerable<TelescopioModel>>(json);
                return View(listaTelescopios);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(telescopios);
                return View(new List<TelescopioModel>());
            }
        }


        [SoloAdminFilter]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Create(TelescopioAltaModel telescopio)
        {
            if (!ModelState.IsValid)
                return View(telescopio);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Telescopio",
                VerboHttp.POST,
                telescopio,
                ObtenerToken()
            );

            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(telescopio);
            }
            TempData["Exito"] = "Telescopio creado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
            return RedirectToAction("Index", "Equipo");
        }


        [HttpGet]
        [SoloAdminFilter]
        public IActionResult Edit(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Telescopio/" + id, VerboHttp.GET, null, ObtenerToken());
            if (respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                TelescopioEditModel telescopio = JsonConvert.DeserializeObject<TelescopioEditModel>(json);
                return View(telescopio);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(new TelescopioEditModel());
            }
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult Edit(int id, TelescopioEditModel telescopio)
        {
            if (!ModelState.IsValid)
                return View(telescopio);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Telescopio/" + id, VerboHttp.PUT, telescopio, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Telescopio editado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Equipo");
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(telescopio);
            }
        }

        [HttpGet]
        [AdminOCoordinadorFilter]
        public IActionResult SociosPorTelescopio(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Telescopio/prestado/" + id, VerboHttp.GET,null, ObtenerToken());
            if (respuesta.IsSuccessStatusCode)
            {
                string json = respuesta.Content.ReadAsStringAsync().Result;
                IEnumerable<UsuarioListadoModel> usuarios = JsonConvert.DeserializeObject<IEnumerable<UsuarioListadoModel>>(json);
                return View(usuarios);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(new List<UsuarioListadoModel>());
            }
        }
    }
}
