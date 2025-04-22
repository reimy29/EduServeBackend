using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Queries.Asistencia;
using MediatR;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduServer_Plataform.Infrastructure.Persistence;

namespace EduServer_Plataform.Application.Handlers.Queries.asistencia
{
    public class GetAsistenciaByIdiomaDocHandler : IRequestHandler<GetAsistenciaByIdiomaDoc, List<AsistenciaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAsistenciaByIdiomaDocHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<AsistenciaDTO>> Handle(GetAsistenciaByIdiomaDoc request, CancellationToken cancellationToken)
        {
            var asistencias = await _context.Asistencia
                .Include(a => a.IdRegistroNavigation)
                    .ThenInclude(r => r.IdGrupoNavigation)
                        .ThenInclude(g => g.IdModuloNavigation)
                            .ThenInclude(m => m.IdIdiomaNavigation) // Carga el idioma
                .Include(a => a.IdRegistroNavigation)
                    .ThenInclude(r => r.IdGrupoNavigation)
                        .ThenInclude(g => g.IdDocenteNavigation)
                            .ThenInclude(d => d.IdPersonaNavigation) // Carga el docente con persona
                .Include(a => a.IdRegistroNavigation)
                    .ThenInclude(r => r.IdEstudianteNavigation)
                        .ThenInclude(e => e.IdPersonaNavigation)
                            .ThenInclude(p => p.IdUserNavigation) // Carga el usuario del estudiante
                .Include(a => a.IdRegistroNavigation)
                    .ThenInclude(r => r.IdEstudianteNavigation) // Incluye estudiante directamente
                .Where(a => a.IdRegistroNavigation.IdGrupoNavigation.IdGrupo == request.IdGrupo
                            && a.IdRegistroNavigation.IdGrupoNavigation.IdDocente == request.IdDocente
                            && a.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                            && a.IdRegistroNavigation.Estado == request.Estado
                            && a.IdRegistroNavigation.IdGrupoNavigation.Habilitado == true
                            && a.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.Habilitado == true
                            && a.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true
                            && a.IdRegistroNavigation.IdGrupoNavigation.IdDocenteNavigation.Habilitado == true
                            && a.IdRegistroNavigation.IdEstudianteNavigation.Habilitado == true)
                .OrderByDescending(a => a.CreadoEn)
                .ToListAsync(cancellationToken);

            // Mapeo a DTO con validaciones
            var asistenciasDTO = asistencias.Select(asistencia =>
            {
                var asistenciaDTO = _mapper.Map<AsistenciaDTO>(asistencia);

                // Mapear información del idioma
                if (asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation?.IdIdiomaNavigation != null)
                {
                    asistenciaDTO.Idioma = new IdiomaDTO
                    {
                        IdIdioma = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.IdIdioma,
                        Nombre = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Nombre
                    };
                }

                // Mapear información del módulo
                if (asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation != null)
                {
                    asistenciaDTO.Modulo = new ModuloDTO
                    {
                        IdModulo = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdModulo,
                        Nombre = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.Nombre,
                        Sigla = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.Sigla,
                        Estado = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.Estado.ToString(),
                        IdIdioma = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdIdioma,
                        IdNivel = asistencia.IdRegistroNavigation.IdGrupoNavigation.IdModuloNavigation.IdNivel
                    };
                }

                // Mapear información del estudiante
                if (asistencia.IdRegistroNavigation.IdEstudianteNavigation?.IdPersonaNavigation != null)
                {
                    asistenciaDTO.Estudiante = new EstudianteDTO
                    {
                        IdEstudiante = asistencia.IdRegistroNavigation.IdEstudianteNavigation.IdEstudiante,
                        IdPersona = asistencia.IdRegistroNavigation.IdEstudianteNavigation.IdPersonaNavigation.IdPersona,
                        Nombre = asistencia.IdRegistroNavigation.IdEstudianteNavigation.IdPersonaNavigation.Nombre,
                        Apellido = asistencia.IdRegistroNavigation.IdEstudianteNavigation.IdPersonaNavigation.Apellido,
                        Username = asistencia.IdRegistroNavigation.IdEstudianteNavigation.IdPersonaNavigation.IdUserNavigation?.UserName
                    };
                }

                return asistenciaDTO;
            }).ToList();

            return asistenciasDTO;
        }
    }
}
