using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ModuloDTO : BaseEntity
    {
        public Guid IdModulo { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }
        public string Estado { get; set; }
        //public DateTime FechaInicio { get; set; }
        //public DateTime FechaFin { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }

        public IdiomaDTO Idioma { get; set; }
        public NivelDTO Nivel { get; set; }
    }
}
