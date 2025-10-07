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
    public enum TipoCongelacion
    {
        Voluntario,
        Institucional
    }
    public partial class Registro : BaseEntity
    {   
        public Registro() { 
            Estado = RegistroEstado.Progreso;  
        }
        public Guid IdRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaReprobado { get; set; }
        public DateTime? FechaCongelado { get; set; }
        public bool EstaCongelado { get; set; }

        //public bool EstaCongelado => Congelado.HasValue;
        public RegistroEstado Estado { get; set; }
        //public TipoCongelacion? Congelado { get; set; }
        public TipoCongelacion? TipoCongelacion { get; set; }
        public float? NotaFinal { get; set; }
        public float? TotalPrecio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdEstudiante { get; set; }

        // Notas del Bloque 1
        public float? ParticipacionBloque1 { get; set; }
        public float? WritingBloque1 { get; set; }
        public float? SpeakingBloque1 { get; set; }
        public float? TareasBloque1 { get; set; }
        public float? ExamenBloque1 { get; set; }
        public float? PromedioBloque1 { get; set; }

        // Notas del Bloque 2
        public float? ParticipacionBloque2 { get; set; }
        public float? WritingBloque2 { get; set; }
        public float? SpeakingBloque2 { get; set; }
        public float? TareasBloque2 { get; set; }
        public float? ExamenBloque2 { get; set; }
        public float? PromedioBloque2 { get; set; }

        public float? PuntosExtras { get; set; }

        public virtual Estudiante IdEstudianteNavigation { get; set; }
        public virtual Grupo IdGrupoNavigation { get; set; }
        public virtual ICollection<Asistencia> Asistencia { get; set; } = new HashSet<Asistencia>();
    }
}
