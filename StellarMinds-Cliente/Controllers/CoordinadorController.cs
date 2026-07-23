using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.Models.Equipos;
using StellarMinds_Cliente.Models.Prestamos;
using StellarMinds_Cliente.Models.Usuarios;
using StellarMinds_Cliente.ManejadorErroresAPI;

namespace StellarMinds_Cliente.Controllers
{
    public class CoordinadorController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public CoordinadorController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"];
        }

        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }

        [SoloCoordinadorFilter]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        [SoloCoordinadorFilter]
        public IActionResult Socios()
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Usuarios/socios", VerboHttp.GET, null, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                IEnumerable<UsuarioListadoModel> socios = JsonConvert.DeserializeObject<IEnumerable<UsuarioListadoModel>>(json);
                return View(socios);
            }

            return View(new List<UsuarioListadoModel>()); // si algo falla mandamos una lista vacia para q no explote todo a la mierda
        }

        // Alta de préstamo
        [HttpGet]
        [SoloCoordinadorFilter]
        public IActionResult AltaPrestamo()
        {
            HttpResponseMessage telescopios = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/telescopios", VerboHttp.GET, null, ObtenerToken());
            HttpResponseMessage monturas = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/monturas", VerboHttp.GET, null, ObtenerToken());
            HttpResponseMessage camaras = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/camaras", VerboHttp.GET, null, ObtenerToken());
            HttpResponseMessage oculares = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/oculares", VerboHttp.GET, null, ObtenerToken());
            HttpResponseMessage socios = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Usuarios/socios", VerboHttp.GET, null, ObtenerToken());

            ViewBag.Telescopios = JsonConvert.DeserializeObject<List<TelescopioModel>>(telescopios.Content.ReadAsStringAsync().Result);
            ViewBag.Monturas = JsonConvert.DeserializeObject<List<MonturaModel>>(monturas.Content.ReadAsStringAsync().Result);
            ViewBag.Camaras = JsonConvert.DeserializeObject<List<CamaraModel>>(camaras.Content.ReadAsStringAsync().Result);
            ViewBag.Oculares = JsonConvert.DeserializeObject<List<OcularModel>>(oculares.Content.ReadAsStringAsync().Result);
            ViewBag.Socios = JsonConvert.DeserializeObject<List<UsuarioListadoModel>>(socios.Content.ReadAsStringAsync().Result);

            return View();
        }

        [HttpPost]
        [SoloCoordinadorFilter]
        public IActionResult AltaPrestamo(PrestamoAltaModel model)
        {
            model.CoordinadorId = HttpContext.Session.GetInt32("IdUsuario").Value; // mandamo id del coordinador logueado
            if (!ModelState.IsValid)
                return View(model);
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Prestamo", VerboHttp.POST, model, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Prestamo creado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index", "Coordinador");
            }
            else
            {
                ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                CargarViewBagAltaPrestamo();
                return View(model);
            }
        }

        private void CargarViewBagAltaPrestamo()
        {
            string token = ObtenerToken();
            ViewBag.Telescopios = JsonConvert.DeserializeObject<List<TelescopioModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/telescopios", VerboHttp.GET, null, token)));
            ViewBag.Monturas = JsonConvert.DeserializeObject<List<MonturaModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/monturas", VerboHttp.GET, null, token)));
            ViewBag.Camaras = JsonConvert.DeserializeObject<List<CamaraModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/camaras", VerboHttp.GET, null, token)));
            ViewBag.Oculares = JsonConvert.DeserializeObject<List<OcularModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Equipo/oculares", VerboHttp.GET, null, token)));
            ViewBag.Socios = JsonConvert.DeserializeObject<List<UsuarioListadoModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "Usuarios/socios", VerboHttp.GET, null, token)));
        }

        [HttpGet]
        [SoloCoordinadorFilter]
        public IActionResult PrestamosSocio(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
            urlBase + $"Coordinador/{id}/prestamos", VerboHttp.GET, null, ObtenerToken());
            if(respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                IEnumerable<PrestamoListadoModel> prestamos = JsonConvert.DeserializeObject<IEnumerable<PrestamoListadoModel>>(json);
                return View(prestamos);
            }
            return View(new List<PrestamoListadoModel>());
        }


        [HttpPost("{idPrestamo}/devolver")]
        [SoloCoordinadorFilter]
        public IActionResult DevolverPrestamo(int idPrestamo)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + $"prestamo/{idPrestamo}/devolver", VerboHttp.PUT, null, ObtenerToken());

            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View();
            }
            TempData["Exito"] = "Prestamo devuelto exitosamente.";
            return RedirectToAction("PrestamosSocio", "Coordinador");
        }

    }







}

