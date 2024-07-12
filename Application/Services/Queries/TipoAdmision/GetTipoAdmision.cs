using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.TipoAdmision
{
    public class GetTipoAdmision : IRequest<TipoAdmisionDTO>
    {
        public Guid IdTipoAdmision { get; set; }
    }
}
