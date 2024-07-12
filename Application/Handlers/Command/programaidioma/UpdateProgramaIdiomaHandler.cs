using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class UpdateProgramaIdiomaHandler : IRequestHandler<UpdateProgramaIdioma, int>
    {
        private readonly eduserverContext _context;

        public UpdateProgramaIdiomaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(UpdateProgramaIdioma request, CancellationToken cancellationToken)
        {
            var programaidioma = await _context.ProgramaIdioma.FindAsync(request.IdProgramaIdioma);
            if (programaidioma == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro los datos del programa idioma seleccionada" });
            }

            programaidioma.IdPrograma = request.IdPrograma ?? programaidioma.IdPrograma;
            programaidioma.IdIdioma = request.IdIdioma ?? programaidioma.IdIdioma;
            
            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se lograron editar los datos, intente nuevamente" });
        }
    }
}
