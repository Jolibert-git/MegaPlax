using Pay.Application.Responses;
using Pay.Domain.Exceptions;
using System.Text.Json;

namespace Pay.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppException ex)
            {
                await WriteAsync(context, (int)ex.StatusCode, ex.Message);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // el cliente canceló la petición: no es un error
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteAsync(context, StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado.");
            }
        }

        private static async Task WriteAsync(HttpContext context, int status, string message)
        {
            if (context.Response.HasStarted) return;

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var body = ApiResponses<object>.Error(message, status, new Dictionary<string, string[]>());
            await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
        }
    }
}

