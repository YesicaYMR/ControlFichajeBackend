using System.Net;
using Catasa.Api.Errors;
using Catasa.Application.Exceptions;
using Newtonsoft.Json;

namespace Catasa.Api.Middlewares;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            httpContext.Response.ContentType = "application/json";
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var result = string.Empty;
            switch (ex)
            {
                case NotFoundException notFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;
                    break;
                case FluentValidation.ValidationException fluentValidationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    var errors= fluentValidationException.Errors.Select(e => e.ErrorMessage).ToArray();
                    var validationJsons= JsonConvert.SerializeObject(errors);
                    result = JsonConvert.SerializeObject(new CodeErrorException(statusCode, errors, validationJsons));
                    break;
                case BadRequestException badRequestException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    break;
                default:
                statusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }
            if(string.IsNullOrEmpty(result))
            {
                result = JsonConvert.SerializeObject(new CodeErrorException(statusCode, new string[] { ex.Message }, ex.StackTrace));
            }
            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsync(result);
        }
    }
}