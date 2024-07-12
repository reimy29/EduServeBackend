using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class CreateNivel : IRequest<Guid>
    {
        public string Nombre { get; set; }
    }
}
