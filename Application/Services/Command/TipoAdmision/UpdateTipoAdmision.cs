using MediatR;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class UpdateTipoAdmision : IRequest<int>
    {
        public long IdTipoAdmision { get; set; }
        public string? Nombre { get; set; }
    }
}
