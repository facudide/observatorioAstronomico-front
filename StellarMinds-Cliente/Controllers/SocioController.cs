using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.ManejadorErroresAPI;
using StellarMinds_Cliente.Models.Equipos;
using StellarMinds_Cliente.Models.ObjetosCelestes;
using StellarMinds_Cliente.Models.Observaciones;
using StellarMinds_Cliente.Models.Prestamos;

namespace StellarMinds_Cliente.Controllers
{
    public class SocioController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public SocioController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"];
        }
        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }

        [HttpGet]
        [SoloSocioFilter]
        public IActionResult Index()
        {
            return View();
        }




        // Alta de observación
        [HttpGet]
        [SoloSocioFilter]
        public IActionResult AltaObservacion()
        {
            int socioId = HttpContext.Session.GetInt32("IdUsuario").Value;
            HttpResponseMessage prestamos = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + $"Prestamo/{socioId}", VerboHttp.GET, null, ObtenerToken());
            HttpResponseMessage objetosCelestes = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "ObjetoCeleste", VerboHttp.GET, null, ObtenerToken());

            ViewBag.Prestamos = JsonConvert.DeserializeObject<List<PrestamoListadoModel>>(prestamos.Content.ReadAsStringAsync().Result);
            ViewBag.ObjetosCelestes = JsonConvert.DeserializeObject<List<ObjetoCelesteModel>>(objetosCelestes.Content.ReadAsStringAsync().Result);

            return View();
        }

        [HttpPost]
        [SoloSocioFilter]
        public IActionResult AltaObservacion(ObservacionAltaModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarViewBagAltaObservacion();
                return View(model);
            }

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Observacion",
                VerboHttp.POST,
                model,
                ObtenerToken()
            );
            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                CargarViewBagAltaObservacion();
                return View(model);
            }

            TempData["Exito"] = "Observación creada exitosamente.";
            return RedirectToAction("Index", "Socio");
        }

        private void CargarViewBagAltaObservacion()
        {
            string token = ObtenerToken();
            int socioId = HttpContext.Session.GetInt32("IdUsuario").Value;
            ViewBag.Prestamos = JsonConvert.DeserializeObject<List<PrestamoListadoModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + $"Prestamo/{socioId}", VerboHttp.GET, null, token)));
            ViewBag.ObjetosCelestes = JsonConvert.DeserializeObject<List<ObjetoCelesteModel>>(
                ClienteHttpAuxiliar.ObtenerBody(ClienteHttpAuxiliar.EnviarSolicitud(urlBase + "ObjetoCeleste", VerboHttp.GET, null, token)));
        }




        [HttpPost]
        [SoloSocioFilter]
        public IActionResult EvaluarObservacion(int prestamoId, int objetoCelesteId)
        {
            // Cambiamos "evaluarEquipo" por "evaluar" y VerboHttp.GET por VerboHttp.POST
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + $"Observacion/evaluar?prestamoId={prestamoId}&objetoCelesteId={objetoCelesteId}",
                VerboHttp.POST, null, ObtenerToken());

            if (respuesta.IsSuccessStatusCode)
            {
                EvaluacionObservacionModel evaluacion = JsonConvert.DeserializeObject<EvaluacionObservacionModel>(
                    respuesta.Content.ReadAsStringAsync().Result);
                evaluacion.PrestamoId = prestamoId;
                evaluacion.ObjetoCelesteId = objetoCelesteId;
                return Json(evaluacion);
            }

            return BadRequest("No se pudo obtener la evaluación de la IA.");
        }




        //Listado de préstamos por mes y año

        [HttpGet]
        [SoloSocioFilter]
        public IActionResult PrestamosPorFecha(int mes, int anio)
        {
            if (mes == 0)
                mes = DateTime.Now.Month;
            if (anio == 0)
                anio = DateTime.Now.Year;

            int usuarioId = HttpContext.Session.GetInt32("IdUsuario").Value;
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(urlBase + $"Prestamo/prestamos/{usuarioId}?mes={mes}&anio={anio}", VerboHttp.GET, null, ObtenerToken());

            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            if (respuesta.IsSuccessStatusCode)
            {
                IEnumerable<PrestamoListadoModel> listado = JsonConvert.DeserializeObject<List<PrestamoListadoModel>>(respuesta.Content.ReadAsStringAsync().Result);
                return View(listado);
            }
            else
            {
                ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
            }

            return View(new List<PrestamoListadoModel>());
        }



    }
}