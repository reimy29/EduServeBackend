using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Grupo : BaseEntity
    {
        public Guid IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string? NombreAntGrupo { get; set; }
        public int Cupos { get; set; }//cupos de tipo int
        public string? CuentaZoom { get; set; }
        public string? ContrasenaZoom {get; set; }//Contraseña, evitar caracteres especiales por compatibilidad. 
        public string? NombreAuxiliar { get; set; }
        public string? CelularAuxiliar { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public Guid IdTurno { get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdModulo { get; set; }
        public Guid IdModalidad { get; set; }
        


        public virtual Turno IdTurnoNavigation { get; set; }
        public virtual Docente IdDocenteNavigation { get; set; }
        public virtual Modulo IdModuloNavigation { get; set; }
        public virtual Modalidad IdModalidadNavigation { get; set; }
        public virtual ICollection<HorarioGrupo> HorarioGrupo { get; set; } = new HashSet<HorarioGrupo>();
        public virtual ICollection<Registro> Registro { get; set; } = new HashSet<Registro>();
        public virtual ICollection<PlazoNotas> PlazoNotas { get; set; } = new HashSet<PlazoNotas>();
    }
}
