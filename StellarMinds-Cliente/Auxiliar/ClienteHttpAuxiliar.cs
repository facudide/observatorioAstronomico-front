
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.Hosting;
using Newtonsoft.Json;
using StellarMinds_Cliente.Enums;
using System.Runtime.InteropServices.ObjectiveC;
using System.Text;

namespace StellarMinds_Cliente.Auxiliar
{
    public class ClienteHttpAuxiliar
    {
        public static HttpResponseMessage EnviarSolicitud(
            string url, VerboHttp verbo, object obj = null, string token=null)
        { 
            HttpClient cliente = new HttpClient();
            Task<HttpResponseMessage> tarea = null;



            if (!string.IsNullOrWhiteSpace(token))
            {
                cliente.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
            }

            if (obj != null)
            {
                string stringJson = JsonConvert.SerializeObject(obj);
                StringContent body = new StringContent(stringJson, Encoding.UTF8, "application/json");
            }

            switch (verbo)
            {
                case VerboHttp.GET:
                    tarea = cliente.GetAsync(url);
                    break;
                case VerboHttp.POST:
                    tarea = cliente.PostAsJsonAsync(url, obj);
                    break;
                case VerboHttp.PUT:
                    tarea = cliente.PutAsJsonAsync(url, obj);
                    break;
                case VerboHttp.DELETE:
                    tarea = cliente.DeleteAsync(url);
                    break;
                default:
                    throw new Exception("VERBO NO VALIDO");
                    break;
            }
            tarea.Wait();
            return tarea.Result;
        }

        public static string ObtenerBody(HttpResponseMessage respuesta)
        { 
            HttpContent body = respuesta.Content;
            Task<string> tarea = body.ReadAsStringAsync();
            tarea.Wait();
            return tarea.Result;
        }
    }
}
