namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class RegistroDTO
    {
        public Guid IdRegistro { get; set; }
        public Guid? IdMateria { get; set; }
        public DateTime FechaInscrito { get; set; }
        public string CodEstudiante { get; set; }
        public string Descripcion { get; set; }
        public bool? Inscrito { get; set; }
        public int? Nota { get; set; }
    }
}
