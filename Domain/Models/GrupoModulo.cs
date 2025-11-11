using System;
using EduServer_Plataform.Models;

namespace EduServer_Plataform.Domain.Models
{
    public class GrupoModulo : BaseEntity
    {
        public Guid IdGrupo { get; set; }
        public Guid IdModulo { get; set; }

        // Navegación
        public virtual Grupo Grupo { get; set; }
        public virtual Modulo Modulo { get; set; }
    }
}
