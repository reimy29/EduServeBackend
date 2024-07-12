using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class DeleteHorario : IRequest<int>
    {
        public Guid IdHorario { get; set; }
    }
}
