using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Dia
{
    public class GetAllDia : IRequest<List<DiaDTO>>
    {
    }
}
