using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class UpdateAsistencia : IRequest<AsistenciaDTO>
    {
        public Guid IdAsistencia { get; set; }
        public DateTime? FechaAsistencia { get; set; }
        public Guid? IdTipoAsistencia { get; set; }
        public Guid? IdRegistro { get; set; }
    }
}
