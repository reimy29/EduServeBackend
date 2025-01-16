using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class CreateTipoAsistencia : IRequest<TipoAsistenciaDTO>
    {
        public string Nombre { get; set; }
        public string Sigla { get; set; }
    }
}
