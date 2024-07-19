using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Grupo
{
    public class GetAllGrupo : IRequest<List<GrupoDocenteResponseDTO>>
    {
    }
}
