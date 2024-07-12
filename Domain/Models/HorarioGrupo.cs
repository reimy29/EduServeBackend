using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class HorarioGrupo:BaseEntity
    {
        public Guid IdHorarioGrupo { get; set; }
        public int? NroAula {  get; set; }
        public Guid IdHorario { get; set; }
        public Guid IdGrupo { get; set; }

        public virtual Grupo IdGrupoNavigation { get; set; }
        public virtual Horario IdHorarioNavigation { get; set; }
    }
}
