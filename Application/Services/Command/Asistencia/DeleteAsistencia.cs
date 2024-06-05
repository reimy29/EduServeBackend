using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class DeleteAsistencia : IRequest<int>
    {
        public Guid IdAsistencia { get; set; }
    }
}
