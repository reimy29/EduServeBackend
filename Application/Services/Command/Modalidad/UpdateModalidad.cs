using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class UpdateModalidad : IRequest<int>
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }
    }
}
