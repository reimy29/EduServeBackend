namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class InscripcionDTO
    {
        public Guid IdEstudiante { get; set; }
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdCursoExtra { get; set; }
    }
}
