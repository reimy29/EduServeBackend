using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class CreateHorario : IRequest<HorarioDTO>
    {
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public Guid IdDia { get; set; }
    }
}
