using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class GrupoDTO : BaseEntity
    {
        public Guid IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string? NombreAntGrupo { get; set; }
        public int Cupos { get; set; }
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom { get; set; }
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public Guid IdTurno { get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdModalidad { get; set; }
        public TurnoDTO? Turno { get; set; }
        public DocenteDTO? Docente { get; set; }
        public ModuloDTO? Modulo { get; set; }
        public ModalidadDTO? Modalidad { get; set; }
        public IdiomaDTO? Idioma { get; set; }
        public List<HorarioDTO> Horarios { get; set; }
    }
}
