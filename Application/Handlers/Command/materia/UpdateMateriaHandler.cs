using EduServer_Plataform.Application.Services.Command.Materia;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.materia
{
    public class UpdateMateriaHandler : IRequestHandler<UpdateMateria,Unit>
    {
        private readonly eduserverContext _context;

        public UpdateMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateMateria request, CancellationToken cancellationToken)
        {
            var materia = await _context.Materia.FindAsync(request.MateriaId);
            if (materia == null)
            {
                throw new Exception("La materia no existe");
            }

            materia.Codigo = request.Codigo ?? materia.Codigo;
            materia.Nombre = request.Nombre ?? materia.Nombre;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return Unit.Value;
            }
            throw new Exception("No se ha actualizado la materia seleccionada");
        }
    }
}
