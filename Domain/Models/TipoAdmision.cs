using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;

namespace EduServer_Plataform.Domain.Models
{
    public class TipoAdmision
    {
        public TipoAdmision() 
        {
            Estudiante = new HashSet<Estudiante>();
        }

        public Guid IdTipoAdmision { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Estudiante> Estudiante { get; set;}
    }
}
