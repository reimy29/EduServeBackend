using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public enum RegistroEstado
    {
        Progreso,
        Reprobado,
        Aprobado,
        Culminado,
    }
    public partial class Registro : BaseEntity
    {   
        public Registro() { 
            Estado = RegistroEstado.Progreso;  
        }
        public Guid IdRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public RegistroEstado Estado { get; set; }
        public int? NotaFinal { get; set; }
        public float TotalPrecio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdEstudiante { get; set; }
        public virtual Estudiante IdEstudianteNavigation { get; set; }
        public virtual Grupo IdGrupoNavigation { get; set; }
    }
}
