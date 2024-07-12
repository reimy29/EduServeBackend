using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.dia
{
    public class DeleteDiaHandler : IRequestHandler<DeleteDia, int>
    {
        private readonly eduserverContext _context;

        public DeleteDiaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteDia request, CancellationToken cancellationToken)
        {
            var dia = await _context
                    .Dia
                    .FindAsync(request.IdDia);

            if (dia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del dia seleccionada" });
            }

            _context.Remove(dia);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del dia" });
        }
    }
}
