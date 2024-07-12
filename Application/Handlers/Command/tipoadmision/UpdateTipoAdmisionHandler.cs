using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class UpdateTipoAdmisionHandler : IRequestHandler<UpdateTipoAdmision, int>
    {
        private readonly eduserverContext _context;

        public UpdateTipoAdmisionHandler(eduserverContext context) 
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateTipoAdmision request, CancellationToken cancellationToken)
        {
            var tipoadmision = await _context.TipoAdmision.FindAsync(request.IdTipoAdmision);

            if (tipoadmision == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de tipo de admision seleccionada" });
            }

            tipoadmision.Nombre = request.Nombre ?? tipoadmision.Nombre;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
