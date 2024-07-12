using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class Inscripcion:BaseEntity
    {   //Dijimos fechaInscripcion esta fuera, porque persona tiene anioAdmision, una inscripcion es solo una vez
        //MetodoPago pertenece a la tabla pago o matricula, (por verse)
        public Guid IdInscripcion { get; set; }
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid IdEstudiante { get; set; }
        public Guid? IdCursoExtra { get; set; }
        /*public Guid IdPago { get; set; }*/

        public virtual Programa IdProgramaNavigation { get; set; }
        public virtual CursoExtra IdCursoExtraNavigation { get; set; }
        public virtual Estudiante IdEstudianteNavigation { get; set; }
        //public virtual Pago IdPagoNavigation { get; set; }
        public virtual ICollection<EleccionIdioma> EleccionIdioma { get; set; } = new HashSet<EleccionIdioma>();
    }
}
