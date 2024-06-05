using EduServer_Plataform.Application.Services.Command.ProgramaMateria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaMateria
{
    public class UpdateProgramaMateriaHandler : IRequestHandler<UpdateProgramaMateria, int>
    {

        private readonly eduserverContext _context;

        public UpdateProgramaMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateProgramaMateria request, CancellationToken cancellationToken)
        {
            var programa = await _context.ProgramaMateria.FindAsync(request.IdMateria);

            if (programa == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "La materia no existe en el programa" });
            }

            programa.IdPrograma = request.IdPrograma ?? programa.IdPrograma;
            programa.IdMateria = request.IdMateria ?? programa.IdMateria;


            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado la materia seleccionada" });
        }
    }
}
