using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class UpdateHorario : IRequest<HorarioDTO>
    {
        public Guid IdHorario { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public Guid? IdDia { get; set; }
    }
}
