using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Turno
{
    public class GetTurnoId : IRequest<TurnoDTO>
    {
        public Guid IdTurno { get; set; }
    }
}
