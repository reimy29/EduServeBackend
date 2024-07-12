using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class CreateHorario : IRequest<Guid>
    {
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public Guid IdDia { get; set; }
    }
}
