using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Notificacion
{
    public class CreateNotificacion : IRequest<NotificacionDTO>
    {
        public Guid IdUsuario { get; set; }
        public string TipoUsuario { get; set; }
        public string Mensaje { get; set; }
        public Guid? IdEstudiante { get; set; }
    }

}