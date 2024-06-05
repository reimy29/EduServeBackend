using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoAsistencia
{
    public class UpdateTipoAsistenciaHandler : IRequestHandler<UpdateTipoAsistencia, int>
    {
        private readonly eduserverContext _context;

        public UpdateTipoAsistenciaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateTipoAsistencia request, CancellationToken cancellationToken)
        {
            var tipoAsistencia = await _context.Tipo.FindAsync(request.IdTipo);
            if (tipoAsistencia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "El tipo de asistencia no existe" });
            }

            tipoAsistencia.Descripcion = request.Descripcion ?? tipoAsistencia.Descripcion;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado la materia seleccionada" });
        }
    }
}
