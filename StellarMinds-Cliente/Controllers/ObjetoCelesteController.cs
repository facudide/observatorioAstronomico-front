using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StellarMinds_Cliente.Auxiliar;
using StellarMinds_Cliente.Enums;
using StellarMinds_Cliente.filtros;
using StellarMinds_Cliente.Models.ObjetosCelestes;
using StellarMinds_Cliente.ManejadorErroresAPI;
using StellarMinds_Cliente.Models.Usuarios;

namespace StellarMinds_Cliente.Controllers
{
    public class ObjetoCelesteController : Controller
    {
        private readonly string urlBase;
        private readonly IConfiguration _configuration;

        public ObjetoCelesteController(IConfiguration configuration)
        {
            _configuration = configuration;
            urlBase = _configuration["ApiSettings:BaseUrl"];
        }

        private string ObtenerToken()
        {
            return HttpContext.Session.GetString("token");
        }


        [HttpGet]
        [LogueadoFilter] 
        public IActionResult Ranking()
        {
            HttpResponseMessage respuesta = ClienteHttpAuxiliar.EnviarSolicitud(
                 urlBase + "ObjetoCeleste/ranking",
                 VerboHttp.GET, null, ObtenerToken()
             );
            if (respuesta.IsSuccessStatusCode)
            {
                string json = ClienteHttpAuxiliar.ObtenerBody(respuesta);
                IEnumerable<ObjetoCelesteRankingModel> ranking = JsonConvert.DeserializeObject<IEnumerable<ObjetoCelesteRankingModel>>(json);
                return View(ranking);
            }
            else
            {
               ViewBag.Error=ManejadorErroresApi.ObtenerMensajeError(respuesta);
            }
            return View(new List<ObjetoCelesteRankingModel>());
        }
    }
}
