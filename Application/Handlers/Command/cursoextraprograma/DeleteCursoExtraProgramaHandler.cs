using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class DeleteCursoExtraProgramaHandler : IRequestHandler<DeleteCursoExtraPrograma, int>
    {
        private readonly eduserverContext _context;

        public DeleteCursoExtraProgramaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteCursoExtraPrograma request, CancellationToken cancellationToken)
        {
            var cursoextraprograma = await _context
                    .CursoExtraPrograma
                    .FindAsync(request.IdCursoExtraPrograma);

            if (cursoextraprograma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del curso extra programa seleccionada" });
            }

            _context.Remove(cursoextraprograma);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del curso extra programa" });
        }
    }
}
