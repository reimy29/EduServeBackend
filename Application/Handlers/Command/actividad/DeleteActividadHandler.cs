using EduServer_Plataform.Application.Services.Command.Actividad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.actividad
{
    public class DeleteActividadHandler : IRequestHandler<DeleteActividad, int>
    {
        private readonly eduserverContext _context;

        public DeleteActividadHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteActividad request, CancellationToken cancellationToken)
        {
            var actividad = await _context.Actividad.FindAsync(request.IdActividad);

            if (actividad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion sobre esta actividad" });
            }

            _context.Remove(actividad);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "ha ocurrido un error al eliminar los datos de la actividad, intente nuevamente" });
        }
    }
}
