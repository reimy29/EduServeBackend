using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioGrupoDTO : BaseEntity
    {
        public Guid IdHorarioGrupo { get; set; }
        public int? NroAula { get; set; }
        public Guid? IdHorario { get; set; }
        public Guid? IdGrupo { get; set; }
    }
}
