using AutoMapper;
using EduServer_Plataform.Application.Services.Command.MateriaActividad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materiaActividad
{
    public class DeleteMateriaActividadHandler : IRequestHandler<DeleteRegistroActividad, int>
    {
        private readonly eduserverContext _context;

        public DeleteMateriaActividadHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteRegistroActividad request, CancellationToken cancellationToken)
        {
            var actividad = await _context.RegistroActividad.FindAsync(request.IdRegistroActividad);

            if (actividad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion sobre la actividad de la materia" });
            }

            _context.Remove(actividad);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "ha ocurrido un error al eliminar los datos de la actividad de la materia, intente nuevamente" });
        }
    }
}
