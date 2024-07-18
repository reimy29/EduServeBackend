namespace EduServer_Plataform.Domain.Models
{
    public partial class Horario : BaseEntity
    {
        public Guid IdHorario { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get;set; }
        public Guid IdDia { get; set; }

        public virtual Dia IdDiaNavigation { get; set; }
        public virtual ICollection<HorarioGrupo> HorarioGrupo { get; set; } = new HashSet<HorarioGrupo>();
    }
}
