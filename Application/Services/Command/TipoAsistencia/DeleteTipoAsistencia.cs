using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class DeleteTipoAsistencia:IRequest<Unit>
    {
        public int idTipo { get; set; }
    }
}
