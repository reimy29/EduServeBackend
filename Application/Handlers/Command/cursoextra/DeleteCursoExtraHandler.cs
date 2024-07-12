using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class DeleteCursoExtraHandler : IRequestHandler<DeleteCursoExtra, int>
    {
        private readonly eduserverContext _context;

        public DeleteCursoExtraHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteCursoExtra request, CancellationToken cancellationToken)
        {
            var cursoextra = await _context
                    .CursoExtra
                    .FindAsync(request.IdCursoExtra);

            if (cursoextra == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del curso extra seleccionada" });
            }

            _context.Remove(cursoextra);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del curso extra" });
        }

    }
}
