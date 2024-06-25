using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class PersonalApoyo : BaseEntity
    {
        public PersonalApoyo()
        {
            DocenteMateria = new HashSet<DocenteMateria>();
        }
        public Guid IdPersonalApoyo { get; set; }
        public string Nombre { get; set; }
        public int Numero { get; set; }

        public virtual ICollection<DocenteMateria> DocenteMateria { get; set; }

    }
}
