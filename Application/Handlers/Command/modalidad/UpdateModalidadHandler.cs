using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class UpdateModalidadHandler : IRequestHandler<UpdateModalidad, int>
    {
        private readonly eduserverContext _context;

        public UpdateModalidadHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateModalidad request, CancellationToken cancellationToken)
        {
            var modalidad = await _context.Modalidad.FindAsync(request.IdModalidad);
            if (modalidad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la modalidad seleccionada" });
            }

            modalidad.Nombre = request.Nombre ?? modalidad.Nombre;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
