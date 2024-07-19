using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetGrupoId : IRequest<GrupoDocenteResponseDTO>
    {
        public Guid IdGrupo { get; set; }
    }
}
