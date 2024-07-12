using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class DeleteRegistroHandler : IRequestHandler<DeleteRegistro, int>
    {
        private readonly eduserverContext _context;

        public DeleteRegistroHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteRegistro request, CancellationToken cancellationToken)
        {
            var registro = await _context
                    .Registro
                    .FindAsync(request.IdRegistro);

            if (registro == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del registro seleccionada" });
            }

            _context.Remove(registro);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del registro" });
        }
    }
}
