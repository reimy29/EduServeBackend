using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class DeleteTurno : IRequest<int>
    {
        public Guid IdTurno { get; set; }
    }
}
