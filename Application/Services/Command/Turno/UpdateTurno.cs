using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class UpdateTurno : IRequest<int>
    {
        public Guid IdTurno { get; set; }
        public string Nombre { get; set; }
    }
}
