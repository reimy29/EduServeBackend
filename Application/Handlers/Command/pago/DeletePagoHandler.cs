using EduServer_Plataform.Application.Services.Command.Pago;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.pago
{
    public class DeletePagoHandler : IRequestHandler<DeletePago, int>
    {
        private readonly eduserverContext _context;

        public DeletePagoHandler(eduserverContext context)
        {
            _context = context;
        }


        public async Task<int> Handle(DeletePago request, CancellationToken cancellationToken)
        {
            var pago = await _context.Pago.FindAsync(request.IdPago);

            if (pago == null)
            {
                throw new Exception("No se encontro el pago seleccionado");
            }

            _context.Remove(pago);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new Exception("No se pudo eliminar los datos del pago seleccionado");
        }
    }
}
