using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class UpdateTipoAdmision : IRequest<TipoAdmisionDTO>
    {
        public Guid IdTipoAdmision { get; set; }
        public string? Nombre { get; set; }
    }
}
