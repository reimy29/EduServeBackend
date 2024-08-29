using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetAllEstudiantesByTipoAdmisionHandler : IRequestHandler<GetAllEstudiantesByTipoAdmision, List<EstudianteDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllEstudiantesByTipoAdmisionHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EstudianteDTO>> Handle(GetAllEstudiantesByTipoAdmision request, CancellationToken cancellationToken)
        {
            var estudiantes = await _context.Estudiante
               .Include(e => e.IdPersonaNavigation)
               .Where(e => e.IdTipoAdmision == request.IdTipoAdmision)
               .ToListAsync(cancellationToken);

            var estudianteDTOs = estudiantes
                .Where(e => e.Habilitado == true) // Filtra solo los estudiantes habilitados
                .Select(e => new EstudianteDTO
                {
                    IdEstudiante = e.IdEstudiante,
                    IdPersona = e.IdPersona, // Asigna IdPersona
                    IdTipoAdmision = e.IdTipoAdmision, // Asigna IdTipoAdmision
                    NombreCompleto = $"{e.IdPersonaNavigation.Nombre} {e.IdPersonaNavigation.Apellido}",
                    //NombreCompleto = e.IdPersonaNavigation.NombreCompleto,
                }).ToList();

            return estudianteDTOs;
        }
    }
}
