using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace EduServer_Plataform.Models
{
    public partial class Idioma : BaseEntity
    {
        public Guid IdIdioma { get; set; }
        public string Sigla { get; set; }
        public string Nombre { get; set; }
 
        public virtual ICollection<Registro> Registro { get; set; } = new HashSet<Registro>();
        public virtual ICollection<DocenteIdioma> DocenteIdioma { get; set; } = new HashSet<DocenteIdioma>();
        public virtual ICollection<ProgramaIdioma> ProgramaIdioma { get; set; } = new HashSet<ProgramaIdioma>();
        public virtual ICollection<Modulo> Modulo { get; set; } = new HashSet<Modulo>();
        public virtual ICollection<EleccionIdioma> EleccionIdioma { get; set; } = new HashSet<EleccionIdioma>();
    }
}

