using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pago
{
    public class DeletePago : IRequest<int>
    {
        public Guid IdPago { get; set; }
    }
}
