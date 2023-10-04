namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class MatriculaDTO
    {
        public Guid IdMatricula { get; set; }
        public Guid? IdPrograma { get; set; }
        public DateTime? FechaPago { get; set; }
        public string CodEstudiante { get; set; }
        public string MetodoPago { get; set; }
        public string Monto { get; set; }
    }
}
