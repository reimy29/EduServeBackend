using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class UpdateIdiomaHandler : IRequestHandler<UpdateIdioma, int>
    {
        private readonly eduserverContext _context;

        public UpdateIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateIdioma request, CancellationToken cancellationToken)
        {
            var idioma = await _context.Idioma.FindAsync(request.IdIdioma);
            if (idioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del idioma seleccionada" });
            }

            idioma.Nombre = request.Nombre ?? idioma.Nombre;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
