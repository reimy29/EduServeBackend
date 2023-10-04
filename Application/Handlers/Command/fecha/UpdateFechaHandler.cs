using EduServer_Plataform.Application.Services.Command.Fecha;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.fecha
{
    public class UpdateFechaHandler : IRequestHandler<UpdateFecha, int>
    {
        private readonly eduserverContext _context;

        public UpdateFechaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateFecha request, CancellationToken cancellationToken)
        {
            var fecha = await _context.Fecha.FindAsync(request.IdFecha);
            if (fecha == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "La fecha no existe" });
            }

            fecha.Modulo = request.modulo ?? fecha.Modulo;
            fecha.Semestre = request.semestre ?? fecha.Semestre;
            fecha.Anio = request.anio ?? fecha.Anio;
   
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se logro actualizar la fecha seleccionada" });
        }
    }
}
