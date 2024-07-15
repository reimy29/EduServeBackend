using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Idioma
{
    public class GetAllIdiomas : IRequest<List<IdiomaDTO>>
    {
    }
}
