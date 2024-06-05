using EduServer_Plataform.Application.Services.Command.ProgramaMateria;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaMateria
{
    public class DeleteProgramaMateriaHandler : IRequestHandler<DeleteProgramaMateria, int>
    {
        private readonly eduserverContext _context;

        public DeleteProgramaMateriaHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(DeleteProgramaMateria request, CancellationToken cancellationToken)
        {
            var programa = await _context
                    .ProgramaMateria
                    .FindAsync(request.IdMateria);

            if (programa == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "No se encontro la materia seleccionada" });
            }

            _context.Remove(programa);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro eliminar la materia" });
        }
    }
}
