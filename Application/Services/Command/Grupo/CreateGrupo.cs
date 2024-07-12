using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class CreateGrupo : IRequest<Guid>
    {
        public string Nombre { get; set; }
        public string Cupos { get; set; }
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdDocente{ get; set; }
        public Guid IdModalidad { get; set; }
    }
}
