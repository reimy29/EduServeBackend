using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.TipoAdmision
{
    public class GetAllTipoAdmision : IRequest<List<TipoAdmisionDTO>>
    {
    }
}
