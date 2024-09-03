using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetAllEstudiantesByProgramaHandler : IRequestHandler<GetAllEstudiantesByPrograma, List<EstudianteDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllEstudiantesByProgramaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EstudianteDTO>> Handle(GetAllEstudiantesByPrograma request, CancellationToken cancellationToken)
        {
            var estudiantes = await _context.Inscripcion
               .Where(i => i.IdPrograma == request.IdPrograma)
               .Include(i => i.IdEstudianteNavigation)
                   .ThenInclude(e => e.IdPersonaNavigation)
                       .ThenInclude(p => p.IdUserNavigation) // Incluye UserValidate
               .Include(i => i.IdEstudianteNavigation)
                   .ThenInclude(e => e.Registro)
               .Include(i => i.IdEstudianteNavigation)
                   .ThenInclude(e => e.IdTipoAdmisionNavigation)
               .Select(i => i.IdEstudianteNavigation)
               .ToListAsync(cancellationToken);

            var estudianteDTOs = estudiantes
                .Where(e => e.Habilitado == true) // Filtra solo los estudiantes habilitados
                .Select(e => new EstudianteDTO
                {
                    IdEstudiante = e.IdEstudiante,
                    IdPersona = e.IdPersona,
                    IdTipoAdmision = e.IdTipoAdmision,
                    Nombre = e.IdPersonaNavigation.Nombre,
                    Apellido = e.IdPersonaNavigation.Apellido,
                    //NombreCompleto = e.IdPersonaNavigation.NombreCompleto,
                    Username = e.IdPersonaNavigation.IdUserNavigation.UserName, // Incluye Username
                    Registros = e.Registro
                        .Where(r => r.Habilitado == true) // Filtra solo los registros habilitados
                        .Select(r => new RegistroDTO
                        {
                            IdRegistro = r.IdRegistro,
                            FechaRegistro = r.FechaRegistro,
                            Estado = r.Estado.ToString(),
                            NotaFinal = r.NotaFinal,
                            TotalPrecio = r.TotalPrecio,
                            IdGrupo = r.IdGrupo,
                            IdEstudiante = r.IdEstudiante
                        }).ToList()
                }).ToList();

            return estudianteDTOs;
        }
    }
}
