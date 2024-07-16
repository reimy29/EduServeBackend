using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Provincia
{
    public class GetAllProvincia : IRequest<List<ProvinciaDTO>>
    {
    }
}
