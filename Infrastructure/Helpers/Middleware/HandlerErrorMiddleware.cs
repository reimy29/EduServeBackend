using Newtonsoft.Json;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Helpers.Middleware
{
    public class HandlerErrorMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HandlerErrorMiddleware> _logger;

        public HandlerErrorMiddleware(RequestDelegate next, ILogger<HandlerErrorMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandlerExceptionAsync(context, ex, _logger);
            }
        }

        private async Task HandlerExceptionAsync(HttpContext context, Exception ex, ILogger<HandlerErrorMiddleware> logger)
        {
            string? message = null;

            switch (ex)
            {
                case HandlerException he:
                    logger.LogError(ex, "Handler error");

                    // Verifica si 'Errores' ya es un string (JSON) o si es un objeto para serializar
                    message = he.Errores is string ? (string)he.Errores : JsonConvert.SerializeObject(he.Errores);

                    context.Response.StatusCode = (int)he.Codigo;
                    break;

                case Exception e:
                    logger.LogError(ex, "Server error");
                    message = string.IsNullOrWhiteSpace(e.Message) ? "An unexpected error occurred." : e.Message;
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            context.Response.ContentType = "application/json";

            // Si el mensaje ya es JSON válido, no lo vuelvas a serializar
            if (message != null && message.StartsWith("{") && message.EndsWith("}"))
            {
                await context.Response.WriteAsync(message);
            }
            else
            {
                var resultado = JsonConvert.SerializeObject(new
                {
                    message = message ?? "An error occurred."
                });

                await context.Response.WriteAsync(resultado);
            }
        }
    }
}
