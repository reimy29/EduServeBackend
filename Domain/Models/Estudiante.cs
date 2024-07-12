using EduServer_Plataform.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EduServer_Plataform.Models
{
    public partial class Estudiante:BaseEntity
    {
        public Guid IdEstudiante { get; set; }
        public Guid IdPersona { get; set; }
        public Guid? IdOrganizacionSocial { get; set; }//aqui corregi
        public Guid IdTipoAdmision { get; set; }

        public virtual Persona IdPersonaNavigation { get; set; }   
        public virtual Inscripcion IdInscripcionNavigation { get; set; }
        public virtual OrganizacionSocial IdOrganizacionSocialNavigation { get; set; }
        public virtual TipoAdmision IdTipoAdmisionNavigation { get; set; }
        public virtual ICollection<Registro> Registro { get; set; } = new HashSet<Registro>();
    }
}