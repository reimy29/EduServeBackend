using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteMateria
{
    public class DeleteDocenteMateriaHandler : IRequestHandler<DeleteDocenteMateria,int>
    {
        private readonly eduserverContext _context;

        public DeleteDocenteMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteDocenteMateria request, CancellationToken cancellationToken)
        {
            var registro = await _context.DocenteMateria.FindAsync(request.IdDocenteMateria);

            if (registro == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No existe informacion sobre esta asignacion del docente a la materia" });
            }

            _context.Remove(registro);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Lo sentimos, no pudimos procesar tu solicitud debido a un error." });
        }
    }
}
