using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class DeleteProgramaHandler : IRequestHandler<DeletePrograma, int>
    {
        private readonly eduserverContext _context;

        public DeleteProgramaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeletePrograma request, CancellationToken cancellationToken)
        {
            var programa = await _context
                    .Programa
                    .FindAsync(request.IdPrograma);

            if (programa == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el programa seleccionada" });
            }

            _context.Remove(programa);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del programa" });
        }

    }
}
