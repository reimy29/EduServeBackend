using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetGrupoIdHandler : IRequestHandler<GetGrupoId, GrupoDTO>
    {
        private readonly IGrupo _IGrupo;

       /* public GetGrupoIdHandler(IGrupo grupo)
        {
            _IGrupo = grupo;
        }*/
        public async Task<GrupoDTO> Handle(GetGrupoId request, CancellationToken cancellationToken)
        {
            var grupo = await _IGrupo.ObtenerGrupoId(request.IdGrupo);
            if (grupo == null)
            {
                throw new Exception("No se encontro registro del grupo");
            }

            return grupo;
        }
    }
}
