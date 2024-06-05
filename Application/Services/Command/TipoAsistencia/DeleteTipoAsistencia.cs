using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class DeleteTipoAsistencia : IRequest<int>
    {
        public Guid idTipo { get; set; }
    }
}
