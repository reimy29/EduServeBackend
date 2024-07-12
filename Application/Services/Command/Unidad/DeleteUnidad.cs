using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class DeleteUnidad : IRequest<int>
    {
        public Guid IdUnidad { get; set; }
    }
}
