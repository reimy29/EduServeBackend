using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.PlazoNotas
{
    public class GetAllPlazoNotas : IRequest<List<PlazoNotasDTO>>
    {
    }
}
