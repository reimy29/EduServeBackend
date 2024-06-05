using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Categoria
{
    public class DeleteCategoria : IRequest<int>
    {
        public Guid idCategoria { get; set; }
    }
}
