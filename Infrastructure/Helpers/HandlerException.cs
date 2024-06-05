using System.Net;

namespace EduServer_Plataform.Infrastructure.Helpers
{
    public class HandlerException : Exception
    {
        public HttpStatusCode Codigo { get; set; }
        public object? Errores { get; set; }

        public HandlerException(HttpStatusCode codigo, object? errores = null)
        {
            Codigo = codigo;
            Errores = errores;
        }
    }
}
