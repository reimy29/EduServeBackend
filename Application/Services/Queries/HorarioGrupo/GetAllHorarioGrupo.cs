using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.HorarioGrupo
{
    public class GetAllHorarioGrupo : IRequest<List<HorarioGrupoDTO>>
    {
    }
}
