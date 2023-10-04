using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pago
{
    public class CreatePago : IRequest<Guid>
    {
        public Guid IdPago { get; set; }
        public string? Inscripcion { get; set; }
        public string? MetodoPago { get; set; }
        public DateTime? FechaPago { get; set; }
        public int? Monto { get; set; }
    }
}
