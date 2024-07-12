using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class CreateHorario : IRequest<Guid>
    {
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public string NroAula { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdDia { get; set; }
    }
}
