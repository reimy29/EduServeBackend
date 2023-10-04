namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class DetallePagoDTO
    {
        public Guid IdDetallepago { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdPago { get; set; }
        public string CodEstudiante { get; set; }
    }
}
