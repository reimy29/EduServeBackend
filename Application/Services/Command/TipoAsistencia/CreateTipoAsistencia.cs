using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class CreateTipoAsistencia:IRequest<int>
    {
        public string Descripcion { get; set; }
    }
}
