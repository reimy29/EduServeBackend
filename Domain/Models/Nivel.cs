using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduServer_Plataform.Domain.Models
{
    public partial class Nivel : BaseEntity
    {
        public Guid IdNivel { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }

        public virtual ICollection<Modulo> Modulo { get; set; } = new HashSet<Modulo>();
    }
}
