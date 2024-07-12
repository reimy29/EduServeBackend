using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class UpdatePais : IRequest<int>
    {
        public long IdPais { get; set; }
        public string? NombrePais { get; set; }
    }
}
