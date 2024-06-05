using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class UpdateTipoAsistencia : IRequest<int>
    {
        public Guid IdTipo { get; set; }
        public string Descripcion { get; set; }
    }
}
