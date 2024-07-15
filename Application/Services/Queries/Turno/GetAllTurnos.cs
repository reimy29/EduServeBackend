using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Turno
{
    public class GetAllTurnos : IRequest<List<TurnoDTO>>
    {
    }
}
