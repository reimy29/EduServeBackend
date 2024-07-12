using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class DeleteIdiomaHandler : IRequestHandler<DeleteIdioma, int>
    {
        private readonly eduserverContext _context;

        public DeleteIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteIdioma request, CancellationToken cancellationToken)
        {
            var idioma = await _context
                    .Idioma
                    .FindAsync(request.IdIdioma);

            if (idioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del idioma seleccionada" });
            }

            _context.Remove(idioma);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del idioma" });
        }

    }
}
