using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class UpdateGrupo : IRequest<GrupoDTO>
    {
        public Guid IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string? NombreAntGrupo { get; set; }
        public int? Cupos { get; set; }
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public Guid? IdTurno { get; set; }
        public Guid? IdDocente { get; set; }
        public Guid? IdModulo { get; set; }
        public Guid? IdModalidad { get; set; }
    }
}
