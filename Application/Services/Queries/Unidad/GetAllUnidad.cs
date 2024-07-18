using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Unidad
{
    public class GetAllUnidad : IRequest<List<UnidadDTO>>
    {
    }
}
