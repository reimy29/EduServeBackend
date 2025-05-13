using EduServer_Plataform.Application.Services.Command.PlazoNotas;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.plazonotas
{
    public class CreateExtensionPlazoNotasHandler : IRequestHandler<CreateExtensionPlazoNotas, Unit>
    {
        private readonly eduserverContext _context;

        public CreateExtensionPlazoNotasHandler(eduserverContext context)
        {
            _context = context;
        }
        public async Task<Unit> Handle(CreateExtensionPlazoNotas request, CancellationToken cancellationToken)
        {
            var fechaInicio = DateTime.UtcNow;
            var fechaFin = fechaInicio.AddDays(request.DiasExtra);

            var nuevaExtension = new PlazoNotas
            {
                IdGrupo = request.IdGrupo,
                IdDocente = request.IdDocente,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                EsExtension = true
            };

            _context.PlazoNotas.Add(nuevaExtension);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
