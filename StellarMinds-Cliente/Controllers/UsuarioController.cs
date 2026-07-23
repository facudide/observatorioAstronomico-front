using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enum;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.ManejadorErroresAPI;
using StellarMinds_Cliente.Models.Usuarios;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace StellarMinds_Cliente.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"] + "Usuarios/";
        }

        [LogueadoFilter]
        //esto existe para probar el manejo de sesion (token, id, usuario, rol) mas adelante fletar.
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(UsuarioLoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                urlBase + "login",
                VerboHttp.POST,
                model
            );

            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error = ManejadorErroresApi.ObtenerMensajeError(respuesta);
                return View(model);
            }

            string jsonResponse = ClienteHttpAuxiliar.ObtenerBody(respuesta);

            UsuarioLogueadoModel logueado =
                JsonConvert.DeserializeObject<UsuarioLogueadoModel>(jsonResponse);

            HttpContext.Session.SetInt32("IdUsuario", logueado.Id);
            HttpContext.Session.SetString("NombreUsuario", logueado.Username);
            HttpContext.Session.SetString("Rol", logueado.Rol.ToString());
            HttpContext.Session.SetString("token", logueado.Token);

            return logueado.Rol switch
            {
                Rol.Socio => RedirectToAction("Index", "Socio"),
                Rol.Administrador => RedirectToAction("Index", "Administrador"),
                Rol.Coordinador => RedirectToAction("Index", "Coordinador"),
                _ => RedirectToAction("Index", "Usuario")
            };
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Usuario");
        }


    } 
}
