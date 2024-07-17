namespace EduServer_Plataform.Domain.Models
{
    public partial class Dia : BaseEntity
    {
        public Guid IdDia { get; set; }
        public string Nombre { get; set; }
        public virtual ICollection<Horario> Horario { get; set; } = new HashSet<Horario>();
    }
}
