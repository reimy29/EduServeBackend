using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioDTO : BaseEntity
    {
        public Guid IdHorario { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public Guid IdDia { get; set; }
        public Guid IdGrupo { get; set; }
        public GrupoDTO Grupo { get; set; }
        public DiaDTO Dia { get; set; }
    }
}
