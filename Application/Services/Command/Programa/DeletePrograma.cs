using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class DeletePrograma : IRequest<int>
    {
        public Guid IdPrograma { get; set; }
    }
}
