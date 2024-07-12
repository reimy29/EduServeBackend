using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class DeleteModuloHandler : IRequestHandler<DeleteModulo, int>
    {
        private readonly eduserverContext _context;

        public DeleteModuloHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteModulo request, CancellationToken cancellationToken)
        {
            var modulo = await _context
                    .Modulo
                    .FindAsync(request.IdModulo);

            if (modulo == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del modulo seleccionada" });
            }

            _context.Remove(modulo);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del modulo" });
        }

    }
}
