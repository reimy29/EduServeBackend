namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class InscripcionDTO
    {
        public DateTime FechaInscripcion { get; set; }
        public string? MetodoPago { get; set; }
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid IdPersona { get; set; }
        public Guid? IdCursoExtra { get; set; }
    }
}
