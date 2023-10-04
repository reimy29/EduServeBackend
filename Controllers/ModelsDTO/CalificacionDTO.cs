namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class CalificacionDTO
    {
        public Guid IdCalificacion { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdNota { get; set; }
        public string CodEstudiante { get; set; }
        public string CodDocente { get; set; }
        public string Descripcion { get; set; }
        public string Inscrito { get; set; }
    }
}
