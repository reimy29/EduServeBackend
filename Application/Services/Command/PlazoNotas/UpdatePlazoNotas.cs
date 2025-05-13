using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.PlazoNotas
{
    public class UpdatePlazoNotas : IRequest<PlazoNotasDTO>
    {
        public Guid IdPlazoNotas { get; set; }
        public Guid? IdGrupo { get; set; }
        public Guid? IdDocente { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool? EsExtension { get; set; }
    }
}
