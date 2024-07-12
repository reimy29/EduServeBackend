using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class CreateTurno : IRequest<Guid>
    {
        public string Nombre { get; set; }
    }
}
