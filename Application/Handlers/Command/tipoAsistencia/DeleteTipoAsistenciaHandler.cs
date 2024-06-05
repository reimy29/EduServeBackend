using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoAsistencia
{
    public class DeleteTipoAsistenciaHandler : IRequestHandler<DeleteTipoAsistencia, int>
    {
        private readonly eduserverContext _context;

        public DeleteTipoAsistenciaHandler(eduserverContext context)
        {
            _context = context;
        }


        public async Task<int> Handle(DeleteTipoAsistencia request, CancellationToken cancellationToken)
        {
            var tipo = await _context
                    .Tipo
                    .FindAsync(request.idTipo);

            if (tipo == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "No se encontro el tipo de asistencia seleccionado" });
            }

            _context.Remove(tipo);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo eliminar el tipo de asistencia, envie los datos nuevamente" });
        }
    }
}
