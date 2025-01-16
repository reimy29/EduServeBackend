namespace EduServer_Plataform.Domain.Models
{
    public partial class Asistencia : BaseEntity
    {
        public Guid IdAsistencia { get; set; }
        public DateTime FechaAsistencia { get; set; }
        public Guid IdTipoAsistencia { get; set; }
        public Guid IdRegistro { get; set; }

        public virtual TipoAsistencia IdTipoAsistenciaNavigation { get; set; }
        public virtual Registro IdRegistroNavigation { get; set; }
    }
}
