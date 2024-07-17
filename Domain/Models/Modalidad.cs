namespace EduServer_Plataform.Domain.Models
{
    public partial class Modalidad : BaseEntity
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
    }
}
