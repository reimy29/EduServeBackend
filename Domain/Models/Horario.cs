namespace EduServer_Plataform.Domain.Models
{
    public class Horario: BaseEntity
    {
        public Guid IdHorario { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get;set; }
        public Guid IdDia { get; set; }

        //saque NroAula porque en un mismo horario pueden estar diferentes grupos con diferentes modulo e idiomas, pero en aulas diferentes 
        //NroAula esta en la tabla intermedia HorarioGrupo

        public virtual Dia IdDiaNavigation { get; set; }
        public virtual ICollection<HorarioGrupo> HorarioGrupo { get; set; } = new HashSet<HorarioGrupo>();
    }
}
