using EduServer_Plataform.Application.Services.Command.Fecha;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.fecha
{
    public class DeleteFechaHandler:IRequestHandler<DeleteFecha,int>
    {
        private readonly eduserverContext _context;

        public DeleteFechaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteFecha request, CancellationToken cancellationToken)
        {
            var fecha = await _context
                    .Fecha
                    .FindAsync(request.idFecha);

            if (fecha == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se encontro la fecha solicitada" });
            }

            _context.Remove(fecha);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "No se logro eliminar la fecha seleccionada" });
        }
    }
}
