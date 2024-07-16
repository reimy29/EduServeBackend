using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class CreateTipoAdmision : IRequest<TipoAdmisionDTO>
    {
        public string Nombre { get; set; }
    }
}
