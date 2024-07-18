using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.EleccionIdioma
{
    public class GetAllEleccionIdioma : IRequest<List<EleccionIdiomaDTO>>
    {
    }
}
