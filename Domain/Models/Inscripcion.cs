using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Inscripcion : BaseEntity
    {  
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
