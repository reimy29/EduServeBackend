using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class UpdateTipoAsistencia : IRequest<TipoAsistenciaDTO>
    {
        public Guid IdTipoAsistencia { get; set; }
        public string? Nombre { get; set; }
        public string? Sigla { get; set; }
    }
}
