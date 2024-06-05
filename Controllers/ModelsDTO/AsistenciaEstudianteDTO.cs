namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class AsistenciaEstudianteDTO
    {
        public string CodDocente { get; set; }
        public string CodEstudiante { get; set; }
        public Guid IdAsistencia { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdTipo { get; set; }
        public DateTime FechaAsistencia { get; set; }
    }
}
