using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class CreateAsistencia : IRequest<AsistenciaDTO>
    {
        public DateTime FechaAsistencia { get; set; }
        public Guid IdTipoAsistencia { get; set; }
        public Guid IdRegistro { get; set; }
    }
}
