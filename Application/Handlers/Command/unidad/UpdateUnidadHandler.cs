using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class UpdateUnidadHandler : IRequestHandler<UpdateUnidad, int>
    {
        private readonly eduserverContext _context;

        public UpdateUnidadHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateUnidad request, CancellationToken cancellationToken)
        {
            var unidad = await _context.Unidad.FindAsync(request.IdUnidad);
            if (unidad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la unidad seleccionada" });
            }

            unidad.NroUnidad = request.NroUnidad ?? unidad.NroUnidad;
            unidad.Nombre = request.Nombre ?? unidad.Nombre;
            unidad.Descripcion = request.Descripcion ?? unidad.Descripcion;
            unidad.Documento = request.Documento ?? unidad.Documento;
            unidad.IdModulo = request.IdModulo ?? unidad.IdModulo;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
