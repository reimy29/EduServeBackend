using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduServer_Plataform.Domain.Models
{
    public class DocenteIdioma : BaseEntity
    {
        public Guid IdDocenteIdioma { get; set; }
        public Guid IdDocente { get; set; }
        public Guid IdIdioma { get; set; }

        public virtual Docente IdDocenteNavigation { get; set; }
        public virtual Idioma IdIdiomaNavigation { get; set; }
    }
}
