using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.RegDocenteMateria
{
    public class UpdateDocenteMateriaHandler : IRequestHandler<UpdateDocenteMateria, int>
    {
        private readonly eduserverContext _context;

        public UpdateDocenteMateriaHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(UpdateDocenteMateria request, CancellationToken cancellationToken)
        {
            var regDocenteMateria = await _context.RegDocenteMateria.FindAsync(request.IdRegDocenteMateria);
            if (regDocenteMateria == null)
            {
                throw new Exception("El registro no se encontró");
            }

            regDocenteMateria.CodDocente = request.CodDocente ?? regDocenteMateria.CodDocente;
            regDocenteMateria.IdFecha = request.IdFecha ?? regDocenteMateria.IdFecha;
            regDocenteMateria.IdMateria = request.IdMateria ?? regDocenteMateria.IdMateria;

            var response = await _context.SaveChangesAsync();

            if (response > 0)
            {
                return response;
            }
            throw new Exception("No se ha logrado actualizar los datos");
        }
    }
}
