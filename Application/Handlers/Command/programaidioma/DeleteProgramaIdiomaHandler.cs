using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class DeleteProgramaIdiomaHandler : IRequestHandler<DeleteProgramaIdioma, int>
    {
        private readonly eduserverContext _context;

        public DeleteProgramaIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteProgramaIdioma request, CancellationToken cancellationToken)
        {
            var programaidioma = await _context
                    .ProgramaIdioma
                    .FindAsync(request.IdProgramaIdioma);

            if (programaidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del programa idioma seleccionada" });
            }

            _context.Remove(programaidioma);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar los datos del programa idioma" });
        }
    }
}
