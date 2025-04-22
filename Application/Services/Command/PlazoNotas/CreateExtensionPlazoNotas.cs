using MediatR;

namespace EduServer_Plataform.Application.Services.Command.PlazoNotas
{
    public class CreateExtensionPlazoNotas : IRequest<Unit>
    {
        public Guid IdGrupo { get; set; }
        public Guid? IdDocente { get; set; }
        public int DiasExtra { get; set; }
    }
}
