using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Catasa.Api.Errors;

public class CodeErrorException : CodeErrorResponse
{
    [JsonProperty("details")]  
    [JsonPropertyName("details")]
    public string? Details { get; set; }
    public CodeErrorException(int statusCode, string[]? message = null, string? details = null) : base(statusCode, message)
    {
        Details = details;
    }
}