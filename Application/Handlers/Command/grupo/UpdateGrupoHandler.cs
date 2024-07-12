using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class UpdateGrupoHandler : IRequestHandler<UpdateGrupo, int>
    {
        private readonly eduserverContext _context;

        public UpdateGrupoHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateGrupo request, CancellationToken cancellationToken)
        {
            var grupo = await _context.Grupo.FindAsync(request.IdGrupo);
            if (grupo == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del grupo seleccionada" });
            }

            grupo.GrupoNombre = request.GrupoNombre ?? grupo.GrupoNombre;
            grupo.Cupos = request.Cupos ?? grupo.Cupos;
            grupo.CuentaZoom = request.CuentaZoom ?? grupo.CuentaZoom;
            grupo.Contraseña = request.Contraseña ?? grupo.Contraseña;
            grupo.NombreAuxiliar = request.NombreAuxiliar ?? grupo.NombreAuxiliar;
            grupo.CelularAuxiliar = request.CelularAuxiliar ?? grupo.CelularAuxiliar;
            grupo.IdModulo = request.IdModulo ?? grupo.IdModulo;
            grupo.IdPersona = request.IdPersona ?? grupo.IdPersona;
            grupo.IdModalidad = request.IdModalidad ?? grupo.IdModalidad;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }

    }
}
