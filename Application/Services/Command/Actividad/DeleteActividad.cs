using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Actividad
{
    public class DeleteActividad : IRequest<int>
    {
        public Guid IdActividad { get; set; }
    }
}
