using EduServer_Plataform.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ModuloDTO
    {
        public Guid IdModulo { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }
        public string Estado { get; set; }//aqui no pasa nada con estado de tipo string, porque ENUM es string
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }
    }
}
