namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class ProgramaDTO
    {
        public Guid IdPrograma { get; set; }
        public Guid IdCategoria { get; set; }
        public Guid IdMateria { get; set; }
        public string Nombre { get; set; }
        public string Duracion { get; set; }
    }
}
