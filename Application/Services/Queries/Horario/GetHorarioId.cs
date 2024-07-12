using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Horario
{
    public class GetHorarioId : IRequest<HorarioDTO>
    {
        public Guid IdHorario { get; set; }
    }
}
