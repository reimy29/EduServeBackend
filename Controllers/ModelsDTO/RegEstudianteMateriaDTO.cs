namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class RegEstudianteMateriaDTO
    {
        public Guid IdRegEstmat { get; set; }
        public string CodEstudiante { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdRegDocMat { get; set; }
    }
}
