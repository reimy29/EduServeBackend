namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class PagoDto
    {
        public Guid IdPago { get; set; }
        public string MetodoPago { get; set; }
        public DateTime FechaPago { get; set; }
        public float MontoTotal { get; set; }
    }
}
