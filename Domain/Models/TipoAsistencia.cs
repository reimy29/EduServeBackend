namespace EduServer_Plataform.Domain.Models
{
    public partial class TipoAsistencia : BaseEntity
    {
        public Guid IdTipoAsistencia { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }

        public virtual ICollection<Asistencia> Asistencia { get; set; } = new HashSet<Asistencia>();
    }
}
