using EduServer_Plataform.Infrastructure.Helpers;
using Ganss.Xss;
using System.Net;
using System.Text;

namespace EduServer_Plataform.Infrastructure.Security.Xss
{
    public class AntiXssMiddleware
    {
        private readonly RequestDelegate _next;

        public AntiXssMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {

            httpContext.Request.EnableBuffering();


            using (var streamReader = new StreamReader
                  (httpContext.Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                var raw = await streamReader.ReadToEndAsync();
                var sanitiser = new HtmlSanitizer();
                var sanitised = sanitiser.Sanitize(raw);

                if (raw != sanitised)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Inyeccion XSS detectada por el sistema." });
                }
            }

            
            httpContext.Request.Body.Seek(0, SeekOrigin.Begin);
            await _next.Invoke(httpContext);
        }
    }
    //Written By Jason Sultana
}
