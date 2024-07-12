using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class CreateModalidad : IRequest<Guid>
    {
        public string Nombre { get; set; }
    }
}
