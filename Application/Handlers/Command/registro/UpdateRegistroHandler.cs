using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.calificacion
{
    public class UpdateRegistroHandler : IRequestHandler<UpdateRegistro, int>
    {
        private readonly eduserverContext _context;

        public UpdateRegistroHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateRegistro request, CancellationToken cancellationToken)
        {
            var calificacion = await _context.Registro.FindAsync(request.IdRegistro);
            if (calificacion == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "Los datos del registro son inexistentes" });
            }

            /*calificacion.Descripcion = request.Descripcion ?? calificacion.Descripcion;
            calificacion.Inscrito = request.Inscrito ?? calificacion.Inscrito;
            calificacion.Nota = request.Nota ?? calificacion.Nota;
*/
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado los datos del registro" });
        }
    }
}
