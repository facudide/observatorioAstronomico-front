using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.ManejadorErroresAPI;

using StellarMinds_Cliente.Models.Equipos;
using StellarMinds_Cliente.Models.Usuarios;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace StellarMinds_Cliente.Controllers
{
    public class EquipoController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public EquipoController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"] + "Equipo/";
        }
        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }


        // GET: EquipoController
        [HttpGet]
        [SoloAdminFilter]
        public IActionResult Index()
        {
            HttpResponseMessage response = ClienteHttpAuxiliar.EnviarSolicitud(urlBase, VerboHttp.GET, null, ObtenerToken());
            if(response.IsSuccessStatusCode)
            {
                string objComoTexto = ClienteHttpAuxiliar.ObtenerBody(response);
                IEnumerable<EquipoModel> lista = JsonConvert.
                    DeserializeObject<IEnumerable<EquipoModel>>(objComoTexto);
                return View(lista);
            }
            else
            {
                ViewBag.msg = ManejadorErroresApi.ObtenerMensajeError(response);
                return View(new List<EquipoModel>());
            }
        }

        [HttpPost]
        [SoloAdminFilter]
        public IActionResult DeleteEquipo(int id) 
        {
            HttpResponseMessage response = ClienteHttpAuxiliar.EnviarSolicitud($"{urlBase}delete/{id}", VerboHttp.DELETE, null, ObtenerToken());
            if (response.IsSuccessStatusCode)
            {
                TempData["Exito"] = "Equipo eliminado exitosamente.";  //TempData es para mandar un mensaje persistente a la view
                return RedirectToAction("Index","Equipo");
            }
            else
            {
                TempData["Error"] = ManejadorErroresApi.ObtenerMensajeError(response);
                return RedirectToAction("Index", "Equipo");
            }
        }


        [HttpGet]
        [SoloAdminFilter]
        public IActionResult Create()
        {
            return View();
        }





       

     
        
    }
}
