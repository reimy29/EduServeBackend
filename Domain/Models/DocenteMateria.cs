using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class DocenteMateria : BaseEntity
    {

        public Guid IdDocenteMateria { get; set; }
        public string CodDocente { get; set; }
        public string? CuentaZoom { get; set; }
        public string? Contraseña { get; set; }
        public DateTime HoraFin { get; set; }
        public DateTime HoraInicio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdMateria { get; set; }
        public Guid IdPersonalApoyo { get; set; }


        public virtual Docente CodDocenteNavigation { get; set; }
        public virtual Materia IdMateriaNavigation { get; set; }
        public virtual Grupo IdGrupoNavigation { get; set; }
        public virtual PersonalApoyo IdPersonalApoyoNavigation { get; set; }
    }
}