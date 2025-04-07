using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.PlazoNotas
{
    public class GetPlazoNotasId : IRequest<PlazoNotasDTO>
    {
        public Guid IdPlazoNotas { get; set; }
    }
}
