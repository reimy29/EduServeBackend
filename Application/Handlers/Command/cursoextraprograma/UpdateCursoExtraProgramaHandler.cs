using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class UpdateCursoExtraProgramaHandler : IRequestHandler<UpdateCursoExtraPrograma, int>
    {
        private readonly eduserverContext _context;

        public UpdateCursoExtraProgramaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateCursoExtraPrograma request, CancellationToken cancellationToken)
        {
            var cursoextraprograma = await _context.CursoExtraPrograma.FindAsync(request.IdCursoExtraPrograma);
            if (cursoextraprograma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de curso extra programa seleccionada" });
            }

            cursoextraprograma.IdCursoExtra = request.IdCursoExtra ?? cursoextraprograma.IdCursoExtra;
            cursoextraprograma.IdPrograma = request.IdPrograma ?? cursoextraprograma.IdPrograma;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
