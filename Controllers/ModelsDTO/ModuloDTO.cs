using EduServer_Plataform.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ModuloDTO
    {
<<<<<<< HEAD
        public Guid IdModulo { get; set; }
        public string Nombre { get; set; }
        public string Sigla { get; set; }
        public string Estado { get; set; }//aqui no pasa nada con estado de tipo string, porque ENUM es string
=======
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }
    }
}
