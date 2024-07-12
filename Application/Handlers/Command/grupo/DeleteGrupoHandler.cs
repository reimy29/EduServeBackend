using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class DeleteGrupoHandler : IRequestHandler<DeleteGrupo, int>
    {
        private readonly eduserverContext _context;

        public DeleteGrupoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteGrupo request, CancellationToken cancellationToken)
        {
            var grupo = await _context
                    .Grupo
                    .FindAsync(request.IdGrupo);

            if (grupo == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del grupo seleccionada" });
            }

            _context.Remove(grupo);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del grupo" });
        }
    }
}
