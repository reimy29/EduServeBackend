using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Fecha
{
    public class DeleteFecha : IRequest<int>
    {
        public Guid idFecha { get; set; }
    }
}
