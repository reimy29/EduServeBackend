using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class DeleteEleccionIdiomaHandler : IRequestHandler<DeleteEleccionIdioma, int>
    {
        private readonly eduserverContext _context;

        public DeleteEleccionIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidioma = await _context
                    .EleccionIdioma
                    .FindAsync(request.IdEleccionIdioma);

            if (eleccionidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la eleccion idioma seleccionada" });
            }

            _context.Remove(eleccionidioma);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la eleccion idioma" });
        }

    }
}
