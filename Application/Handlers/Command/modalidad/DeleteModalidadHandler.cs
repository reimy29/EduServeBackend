using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class DeleteModalidadHandler : IRequestHandler<DeleteModalidad, int>
    {
        private readonly eduserverContext _context;

        public DeleteModalidadHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteModalidad request, CancellationToken cancellationToken)
        {
            var modalidad = await _context
                    .Modalidad
                    .FindAsync(request.IdModalidad);

            if (modalidad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la modalidad seleccionada" });
            }

            _context.Remove(modalidad);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la modalidad" });
        }

    }
}
