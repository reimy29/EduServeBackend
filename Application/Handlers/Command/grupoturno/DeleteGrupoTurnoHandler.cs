using EduServer_Plataform.Application.Services.Command.GrupoTurno;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupoturno
{
    public class DeleteGrupoTurnoHandler : IRequestHandler<DeleteGrupoTurno, int>
    {
        private readonly eduserverContext _context;

        public DeleteGrupoTurnoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteGrupoTurno request, CancellationToken cancellationToken)
        {
            var grupoturno = await _context
                    .GrupoTurno
                    .FindAsync(request.IdGrupoTurno);

            if (grupoturno == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del grupo turno seleccionada" });
            }

            _context.Remove(grupoturno);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del grupo turno" });
        }
    }
}
