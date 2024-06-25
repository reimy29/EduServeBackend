using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class RegistroActividad : BaseEntity
    {
        public Guid IdRegistroActividad { get; set; }
        public Guid IdActividad { get; set; }
        public Guid IdRegistro { get; set; }


        public virtual Registro IdRegistroNavigation { get; set; }
        public virtual Actividad IdActividadNavigation { get; set; }
    }
}
