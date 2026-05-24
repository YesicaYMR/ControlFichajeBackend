using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Catasa.Api.Errors;

    public class CodeErrorResponse
    {
        [JsonProperty("statusCode")]  
        [JsonPropertyName("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("message")]  
        [JsonPropertyName("message")]
        public string[]? Message { get; set; }
   

    public CodeErrorResponse (int statusCode, string[]? message = null)
    {
       StatusCode = statusCode;
       if(message is null){
        Message = new string[0];
        var text =  GetDefaultMessageForStatusCode(statusCode) ;
        Message[0]=text;
       }
        else
        {
            Message = message;
        }
    }


    private string GetDefaultMessageForStatusCode(int statusCode)
    {
        return statusCode switch
        {
            400 => "El request enviado tiene errores",
            401 => "Sin autorización para acceder a este recurso",
            403 => "Acceso denegado",
            404 => "Recurso no encontrado",
            500 => "Error interno del servidor",
            _ => "Ocurrió un error"
        };
    }
 
    }