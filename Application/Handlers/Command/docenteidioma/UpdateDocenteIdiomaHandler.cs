using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class UpdateDocenteIdiomaHandler : IRequestHandler<UpdateDocenteIdioma, int>
    {
        private readonly eduserverContext _context;

        public UpdateDocenteIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateDocenteIdioma request, CancellationToken cancellationToken)
        {
            var docenteidioma = await _context.DocenteIdioma.FindAsync(request.IdDocenteIdioma);
            if (docenteidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de docente idioma seleccionada" });
            }

            docenteidioma.IdPersona = request.IdPersona ?? docenteidioma.IdPersona;
            docenteidioma.IdIdioma = request.IdIdioma ?? docenteidioma.IdIdioma;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
