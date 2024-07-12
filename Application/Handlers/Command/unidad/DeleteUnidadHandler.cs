using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class DeleteUnidadHandler : IRequestHandler<DeleteUnidad, int>
    {
        private readonly eduserverContext _context;

        public DeleteUnidadHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteUnidad request, CancellationToken cancellationToken)
        {
            var unidad = await _context
                    .Unidad
                    .FindAsync(request.IdUnidad);

            if (unidad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la unidad seleccionada" });
            }

            _context.Remove(unidad);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la unidad" });
        }
    }
}
