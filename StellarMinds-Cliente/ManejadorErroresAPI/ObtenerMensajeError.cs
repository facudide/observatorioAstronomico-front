using System;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;

namespace StellarMinds_Cliente.ManejadorErroresAPI
{
    public static class ManejadorErroresApi
    {
        public static string ObtenerMensajeError(HttpResponseMessage respuesta)
        {
            string errorBody = respuesta.Content.ReadAsStringAsync().Result;

            // Si la API mandó un mensaje en el body, intentamos sacar el texto limpio
            if (!string.IsNullOrWhiteSpace(errorBody))
            {
                try
                {
                    var formatoAnonimo = new { message = "" };
                    var errorDeserializado = JsonConvert.DeserializeAnonymousType(errorBody, formatoAnonimo);

                    if (errorDeserializado != null && !string.IsNullOrEmpty(errorDeserializado.message))
                        return errorDeserializado.message;

                    // Si vino JSON pero sin "message", devolvemos el body crudo igual
                    return errorBody;
                }
                catch
                {
                    return errorBody;
                }
            }

            // Si el body vino vacío, un switch rápido de respaldo para zafar
            return respuesta.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "No tenés permisos o tu sesión expiró.",
                HttpStatusCode.Forbidden => "No tenés el rol necesario para entrar acá.",
                HttpStatusCode.NotFound => "El recurso solicitado no se encontró.",
                HttpStatusCode.InternalServerError => "Error interno en el servidor. Intente más tarde.",
                _ => "Ocurrió un error inesperado al procesar la solicitud."
            };
        }
    }
}
