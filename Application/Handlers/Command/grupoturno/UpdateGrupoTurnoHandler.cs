using EduServer_Plataform.Application.Services.Command.GrupoTurno;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupoturno
{
    public class UpdateGrupoTurnoHandler : IRequestHandler<UpdateGrupoTurno, int>
    {
        private readonly eduserverContext _context;

        public UpdateGrupoTurnoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateGrupoTurno request, CancellationToken cancellationToken)
        {
            var grupoturno = await _context.GrupoTurno.FindAsync(request.IdGrupoTurno);
            if (grupoturno == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del grupo de turno seleccionada" });
            }
            grupoturno.IdGrupo = request.IdGrupo ?? grupoturno.IdGrupo;
            grupoturno.IdTurno = request.IdTurno ?? grupoturno.IdTurno;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
