using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class CreatePais : IRequest<Guid>
    {
        public string Nombre { get; set; }
    }
}
