using EduServer_Plataform.Application.Services.Command.Actividad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.actividad
{
    public class UpdateActividadHandler : IRequestHandler<UpdateActividad, int>
    {
        private readonly eduserverContext _context;

        public UpdateActividadHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateActividad request, CancellationToken cancellationToken)
        {
            var actividad = await _context.Actividad.FindAsync(request.IdActividad);
            if (actividad == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "Actividad no encontrada" });
            }


            actividad.Nombre = request.Nombre ?? actividad.Nombre;
            actividad.Descripcion = request.Descripcion ?? actividad.Descripcion;
            actividad.Nota = request.Nota ?? actividad.Nota;
            actividad.Ponderacion = request.Ponderacion ?? actividad.Ponderacion;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La solicitud es invalida debido a un error inesperado" });
        }
    }
}
