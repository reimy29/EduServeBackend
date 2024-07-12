using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetEstudianteHandler : IRequestHandler<GetEstudianteByName, List<EstudianteDTO>>
    {
        private readonly eduserverContext _context;

        public GetEstudianteHandler(eduserverContext context)
        {
            _context = context;
        }

        public async Task<List<EstudianteDTO>> Handle(GetEstudianteByName request, CancellationToken cancellationToken)
        {
            // Consulta con outer join
            var query =
                from est in _context.Estudiante
                join per in _context.Persona on est.IdPersona equals per.IdPersona into gj
                from subpet in gj.DefaultIfEmpty()
                where subpet.NombreCompleto.Contains(request.NombreCompleto)
                select new EstudianteDTO
                {
                    IdPersona = est.IdPersona,
                    IdOrganizacionSocial = est.IdOrganizacionSocial,
                    IdTipoAdmision = est.IdTipoAdmision
                };

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }
    }
}
