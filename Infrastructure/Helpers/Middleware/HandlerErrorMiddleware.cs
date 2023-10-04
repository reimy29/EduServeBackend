using EduServer_Plataform.Infrastructure.Helpers;
using Microsoft.AspNetCore.Http;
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
            catch(Exception ex)
            {
                await HandlerExceptionAsync(context,ex,_logger);
            }
        }

        private async Task HandlerExceptionAsync(HttpContext context, Exception ex, ILogger<HandlerErrorMiddleware> logger)
        {
            object ?errors = null;

            switch (ex)
            {
                case HandlerException he:
                    logger.LogError(ex,"Handler error");
                    errors = he.Errores;
                    context.Response.StatusCode = (int)he.Codigo;
                    break;

                case Exception e:
                    logger.LogError(ex, "Error server");
                    errors = string.IsNullOrWhiteSpace(e.Message) ? "error" : e.Message;
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }
            context.Response.ContentType = "application/json";
            if (errors != null)
            {
                var resultado = JsonConvert.SerializeObject(new {errors });

                await context.Response.WriteAsync(resultado);

            }

        }
    }
}
