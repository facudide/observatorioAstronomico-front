using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.Models.Auditorias;
using StellarMinds_Cliente.Models.Prestamos;
using StellarMinds_Cliente.Models.Usuarios;
using StellarMinds_Cliente.ManejadorErroresAPI;
namespace StellarMinds_Cliente.Controllers
{
    public class AdministradorController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public AdministradorController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"];
        }

        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }

        [SoloAdminFilter]
        public IActionResult Index()
        {
            return View();
        }



        [SoloAdminFilter]
        public IActionResult AltaUsuario()
        {
            return View();
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult AltaUsuario(UsuarioAltaModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Usuarios",
                VerboHttp.POST,
                model,
                ObtenerToken()
            );

            if (!respuesta.IsSuccessStatusCode)
            {
              ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
            return View(model);
            }
            TempData["Exito"] = "Usuario creado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
            return RedirectToAction("Index", "Administrador");
        }



        [HttpGet]
        [SoloAdminFilter]
        public IActionResult ListadoPrestamosXCoordinador(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "Usuarios/coordinadores",
                VerboHttp.GET,
                null,
                ObtenerToken()
            );

            ViewBag.Coordinadores = JsonConvert.DeserializeObject<List<UsuarioListadoModel>>(ClienteHttpAuxiliar.ObtenerBody(respuesta));
            ViewBag.CoordinadorIdSeleccionado = id;

            if (id != 0)
            {
                HttpResponseMessage respuestaPrestamos = ClienteHttpAuxiliar.EnviarSolicitud(
                    urlBase + $"Prestamo/PrestamosCoordinador/{id}",
                    VerboHttp.GET,
                    null,
                    ObtenerToken()
                );
                ViewBag.Prestamos = JsonConvert.DeserializeObject<List<PrestamoListadoModel>>(ClienteHttpAuxiliar.ObtenerBody(respuestaPrestamos));
            }

            return View();
        }


        [HttpGet]
        [SoloAdminFilter]
        public IActionResult AuditoriasPrestamo(int id)
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + $"Prestamo/auditorias/{id}",
                VerboHttp.GET,
                null,
                ObtenerToken()
            );

            ViewBag.Auditorias = JsonConvert.DeserializeObject<List<AuditoriaPrestamoModel>>(ClienteHttpAuxiliar.ObtenerBody(respuesta));
            ViewBag.PrestamoId = id;

            return View();
        }
    }
}


