using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class UpdateHorario : IRequest<int>
    {
        public Guid IdHorario { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string NroAula { get; set; }
        public Guid? IdGrupo { get; set; }
        public Guid? IdDia { get; set; }
    }
}
