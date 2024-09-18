using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class UpdateNivel : IRequest<NivelDTO>
    {
        public Guid? IdNivel { get; set; }
        public string? Nombre { get; set; }
        public string Sigla { get; set; }
    }
}
