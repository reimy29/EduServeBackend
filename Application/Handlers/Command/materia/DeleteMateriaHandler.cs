using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materia
{
    public class DeleteMateriaHandler : IRequestHandler<DeleteMateria, int>
    {
        private readonly eduserverContext _context;

        public DeleteMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(DeleteMateria request, CancellationToken cancellationToken)
        {
            var materia = await _context
                    .Materia
                    .FindAsync(request.MateriaId);

            if (materia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "No se encontro la materia seleccionada, verifique que sea correcto" });
            }

            _context.Remove(materia);

            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo eliminar la materia requerida" });
        }
    }
}
