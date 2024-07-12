using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class DeletePais : IRequest<int>
    {
        public Guid IdPais { get; set; }
    }
}
