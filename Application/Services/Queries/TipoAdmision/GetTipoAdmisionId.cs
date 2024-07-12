using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.TipoAdmision
{
    public class GetTipoAdmisionId : IRequest<TipoAdmisionDTO>
    {
        public Guid IdTipoAdmision { get; set; }
    }
}
