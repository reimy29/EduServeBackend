using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.materia
{
    public class UpdateMateriaHandler : IRequestHandler<UpdateMateria, int>
    {
        private readonly eduserverContext _context;

        public UpdateMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateMateria request, CancellationToken cancellationToken)
        {
            var materia = await _context.Materia.FindAsync(request.MateriaId);
            if (materia == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "La materia no existe" });
            }

            materia.Codigo = request.Codigo ?? materia.Codigo;
            materia.Nombre = request.Nombre ?? materia.Nombre;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado la materia seleccionada" });
        }
    }
}
