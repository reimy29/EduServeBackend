namespace EduServer_Plataform.Domain.Models
{
    public partial class CursoExtra : BaseEntity
    {
        public Guid IdCursoExtra { get; set; }
        public string Nombre { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public virtual ICollection<Inscripcion> Inscripcion { get; set; } = new HashSet<Inscripcion>();
        public virtual ICollection<CursoExtraPrograma> CursoExtraPrograma { get; set; } = new HashSet<CursoExtraPrograma>();
    }
}
