namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ModuloDTO
    {
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdNivel { get; set; }
    }
}
