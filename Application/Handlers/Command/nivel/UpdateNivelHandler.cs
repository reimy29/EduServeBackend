using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class UpdateNivelHandler : IRequestHandler<UpdateNivel, int>
    {
        private readonly eduserverContext _context;

        public UpdateNivelHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateNivel request, CancellationToken cancellationToken)
        {
            var nivel = await _context.Nivel.FindAsync(request.IdNivel);
            if (nivel == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del nivel seleccionada" });
            }

            nivel.Nombre = request.Nombre ?? nivel.Nombre;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
