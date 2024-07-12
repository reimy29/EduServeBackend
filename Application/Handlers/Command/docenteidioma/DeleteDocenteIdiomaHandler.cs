using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class DeleteDocenteIdiomaHandler : IRequestHandler<DeleteDocenteIdioma, int>
    {
        private readonly eduserverContext _context;

        public DeleteDocenteIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteDocenteIdioma request, CancellationToken cancellationToken)
        {
            var docenteidioma = await _context
                    .DocenteIdioma
                    .FindAsync(request.IdDocenteIdioma);

            if (docenteidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos de docente idioma seleccionada" });
            }

            _context.Remove(docenteidioma);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos de docente idioma" });
        }
    }
}
