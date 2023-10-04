using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class UpdateTipoAsistencia:IRequest<int>
    {
        public int IdTipo { get; set; }
        public string Descripcion { get; set; }
    }
}
