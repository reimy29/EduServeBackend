using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class DeleteNivelHandler : IRequestHandler<DeleteNivel, int>
    {
        private readonly eduserverContext _context;

        public DeleteNivelHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteNivel request, CancellationToken cancellationToken)
        {
            var nivel = await _context
                    .Nivel
                    .FindAsync(request.IdNivel);

            if (nivel == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del nivel seleccionada" });
            }

            _context.Remove(nivel);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del nivel" });
        }

    }
}
