using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class DeleteModalidad : IRequest<int>
    {
        public Guid IdModalidad { get; set; }
    }
}
