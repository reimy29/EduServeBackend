using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Nivel
{
    public class GetNivelId : IRequest<NivelDTO>
    {
        public Guid IdNivel { get; set; }
    }
}
