using EduServer_Plataform.Application.Services.Command.Pago;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.pago
{
    public class UpdatePagoHandler : IRequestHandler<UpdatePago, int>
    {

        private readonly eduserverContext _context;

        public UpdatePagoHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdatePago request, CancellationToken cancellationToken)
        {
            var pago = await _context.Pago.FindAsync(request.IdPago);
            if (pago == null)
            {
                throw new Exception("La pago no existe");
            }

            pago.Inscripcion = request.Inscripcion ?? pago.Inscripcion;
            pago.MetodoPago = request.MetodoPago ?? pago.MetodoPago;
            pago.FechaPago = request?.FechaPago ?? pago.FechaPago;
            pago.Monto = request?.Monto ?? pago.Monto;
            

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new Exception("No se ha editado los datos del pago");
        }
    }
}
