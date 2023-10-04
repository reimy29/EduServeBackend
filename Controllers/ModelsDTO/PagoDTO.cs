namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PagoDto
    {
        public Guid IdPago { get; set; }
        public string? Inscripcion { get; set; }
        public string? MetodoPago { get; set; }
        public DateTime? FechaPago { get; set; }
        public int? Monto { get; set; }
    }
}
