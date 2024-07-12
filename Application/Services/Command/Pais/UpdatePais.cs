using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class UpdatePais : IRequest<int>
    {
        public Guid IdPais { get; set; }
        public string? Nombre { get; set; }

    }
}
