namespace EduServer_Plataform.Domain.Models
{
    public partial class Turno : BaseEntity
    {
        public Guid IdTurno { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
    }
}
