using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class UpdateEleccionIdiomaHandler : IRequestHandler<UpdateEleccionIdioma, int>
    {
        private readonly eduserverContext _context;

        public UpdateEleccionIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateEleccionIdioma request, CancellationToken cancellationToken)
        {
            var eleccionidioma = await _context.EleccionIdioma.FindAsync(request.IdEleccionIdioma);
            if (eleccionidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la eleccion idioma seleccionada" });
            }

            eleccionidioma.IdInscripcion = request.IdInscripcion ?? eleccionidioma.IdInscripcion;
            eleccionidioma.IdIdioma = request.IdIdioma ?? eleccionidioma.IdIdioma;
            eleccionidioma.IdModulo = request.IdModulo ?? eleccionidioma.IdModulo;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
