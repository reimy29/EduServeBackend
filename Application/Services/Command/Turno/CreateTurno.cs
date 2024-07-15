using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class CreateTurno : IRequest<TurnoDTO>
    {
        public string Nombre { get; set; }
    }
}
