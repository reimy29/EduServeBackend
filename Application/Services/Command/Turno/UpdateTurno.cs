using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class UpdateTurno : IRequest<TurnoDTO>
    {
        public Guid? IdTurno { get; set; }
        public string Nombre { get; set; }
    }
}
