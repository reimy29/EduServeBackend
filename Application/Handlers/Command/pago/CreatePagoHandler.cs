using EduServer_Plataform.Application.Services.Command.Pago;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pago;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.pago
{
    public class CreatePagoHandler : IRequestHandler<CreatePago, Guid>
    {

        private readonly IPago _tiporepository;

        public CreatePagoHandler(IPago tiporepository)
        {
            _tiporepository = tiporepository;
        }

        public async Task<Guid> Handle(CreatePago request, CancellationToken cancellationToken)
        {
            var pago = new PagoDto
            {
                Inscripcion = request.Inscripcion,
                MetodoPago = request.MetodoPago,
                FechaPago = request.FechaPago,
                Monto = request.Monto
            };

            var resultado = await _tiporepository.RegisterPago(pago);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            
            throw new Exception("No se logro registrar el pago");
        }
    }
}
