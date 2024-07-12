using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduServer_Plataform.Domain.Models
{
    public class Modalidad
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Grupo> Grupo { get; set; } = new HashSet<Grupo>();
    }
}
