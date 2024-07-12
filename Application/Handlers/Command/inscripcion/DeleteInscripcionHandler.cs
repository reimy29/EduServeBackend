using EduServer_Plataform.Application.Services.Command.Inscripcion;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.inscripcion
{
    public class DeleteInscripcionHandler : IRequestHandler<DeleteInscripcion, int>
    {
        private readonly eduserverContext _context;

        public DeleteInscripcionHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteInscripcion request, CancellationToken cancellationToken)
        {
            var inscripcion = await _context
                    .Inscripcion
                    .FindAsync(request.IdInscripcion);

            if (inscripcion == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro la inscripcion seleccionada" });
            }

            _context.Remove(inscripcion);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de la inscripcion" });
        }

    }
}
