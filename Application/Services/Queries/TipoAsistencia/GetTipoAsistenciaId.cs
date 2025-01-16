using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.TipoAsistencia
{
    public class GetTipoAsistenciaId : IRequest<TipoAsistenciaDTO>
    {
        public Guid IdTipoAsistencia { get; set; }
    }
}
