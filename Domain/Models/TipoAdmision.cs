<<<<<<< HEAD
﻿using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class TipoAdmision:BaseEntity
    {
        public Guid IdTipoAdmision { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Estudiante> Estudiante { get; set; } = new HashSet<Estudiante>();
=======
﻿using EduServer_Plataform.Domain.Models;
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
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
