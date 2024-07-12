using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class UpdateInscripcionHandler : IRequestHandler<UpdateInscripcion, int>
    {
        private readonly eduserverContext _context;

        public UpdateInscripcionHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateInscripcion request, CancellationToken cancellationToken)
        {
            var inscripcion = await _context.Inscripcion.FindAsync(request.IdInscripcion);
            if (inscripcion == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de la inscripcion seleccionada" });
            }

            inscripcion.FechaInscripcion = request.FechaInscripcion ?? inscripcion.FechaInscripcion;
            inscripcion.MetodoPago = request.MetodoPago ?? inscripcion.MetodoPago;
            inscripcion.Descripcion = request.Descripcion ?? inscripcion.Descripcion;
            inscripcion.IdPrograma = request.IdPrograma ?? inscripcion.IdPrograma;
            inscripcion.IdPersona = request.IdPersona ?? inscripcion.IdPersona;
            inscripcion.IdCursoExtra = request.IdCursoExtra ?? inscripcion.IdCursoExtra;
           
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
