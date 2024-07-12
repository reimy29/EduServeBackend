using EduServer_Plataform.Models;
using System.Reflection;

namespace EduServer_Plataform.Domain.Models
{
    public class Unidad: BaseEntity
    {
        public Guid IdUnidad { get; set; }
        public int NroUnidad { get; set; } //de tipo int
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Documento { get; set; }
        public Guid IdModulo { get; set; }

        public virtual Modulo IdModuloNavigation { get; set; }
    }
}
