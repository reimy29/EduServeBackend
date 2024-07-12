using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Horario
{
    public class GetHorarioById : IRequest<HorarioDTO>
    {
        public Guid IdHorario { get; set; }
    }
}
