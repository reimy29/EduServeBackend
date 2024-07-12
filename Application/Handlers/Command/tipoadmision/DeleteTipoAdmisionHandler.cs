using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class DeleteTipoAdmisionHandler : IRequestHandler<DeleteTipoAdmision, int>
    {
        private readonly eduserverContext _context;

        public DeleteTipoAdmisionHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteTipoAdmision request, CancellationToken cancellationToken)
        {
            var tipoadmision = await _context
                .TipoAdmision
                .FindAsync(request.IdTipoAdmision);

            if (tipoadmision == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el tipo de admision seleccionada" });
            }

            _context.Remove(tipoadmision);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar el dato de tipo admision" });
        }

    }
}
