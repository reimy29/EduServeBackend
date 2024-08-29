using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetAllRegistrosByDocenteHandler : IRequestHandler<GetAllRegistrosByDocente, List<RegistroDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllRegistrosByDocenteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<RegistroDTO>> Handle(GetAllRegistrosByDocente request, CancellationToken cancellationToken)
        {
            var registros = await _context.Registro
               .Include(r => r.IdGrupoNavigation)
                   .ThenInclude(g => g.IdModuloNavigation)
                       .ThenInclude(m => m.IdIdiomaNavigation)
               .Include(r => r.IdGrupoNavigation)
                   .ThenInclude(g => g.IdDocenteNavigation)
                       .ThenInclude(d => d.IdPersonaNavigation)
               .Include(r => r.IdEstudianteNavigation)
                   .ThenInclude(e => e.IdPersonaNavigation)
                       .ThenInclude(p => p.IdUserNavigation) // Navega desde Estudiante -> Persona -> User
               .Include(r => r.IdEstudianteNavigation)
                   .ThenInclude(e => e.IdTipoAdmisionNavigation)
               .Where(r => r.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                            && r.IdGrupoNavigation.IdDocente == request.IdDocente
                            && r.Estado == request.Estado
                            && r.IdGrupo == request.IdGrupo
                            && r.IdGrupoNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdModuloNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdDocenteNavigation.Habilitado == true
                            && r.IdEstudianteNavigation.Habilitado == true)
               .OrderByDescending(e => e.CreadoEn)
               .ToListAsync(cancellationToken);

            // Mapeo y creación del DTO
            var registrosDTO = registros.Select(registro =>
            {
                var registroDTO = _mapper.Map<RegistroDTO>(registro);

                // Mapear información del docente
                if (registro.IdGrupoNavigation.IdDocenteNavigation?.IdPersonaNavigation != null)
                {
                    registroDTO.Docente = new DocenteDTO
                    {
                        IdDocente = registro.IdGrupoNavigation.IdDocenteNavigation.IdDocente,
                        IdPersona = registro.IdGrupoNavigation.IdDocenteNavigation.IdPersona,
                        NombreCompleto = $"{registro.IdGrupoNavigation.IdDocenteNavigation.IdPersonaNavigation.Nombre} {registro.IdGrupoNavigation.IdDocenteNavigation.IdPersonaNavigation.Apellido}"
                        //NombreCompleto = registro.IdGrupoNavigation.IdDocenteNavigation.IdPersonaNavigation.NombreCompleto
                    };
                }

                // Mapear información del idioma
                if (registro.IdGrupoNavigation.IdModuloNavigation?.IdIdiomaNavigation != null)
                {
                    registroDTO.Idioma = new IdiomaDTO
                    {
                        IdIdioma = registro.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.IdIdioma,
                        Nombre = registro.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Nombre
                    };
                }

                // Mapear información del módulo
                if (registro.IdGrupoNavigation.IdModuloNavigation != null)
                {
                    registroDTO.Modulo = new ModuloDTO
                    {
                        IdModulo = registro.IdGrupoNavigation.IdModuloNavigation.IdModulo,
                        Nombre = registro.IdGrupoNavigation.IdModuloNavigation.Nombre,
                        Sigla = registro.IdGrupoNavigation.IdModuloNavigation.Sigla,
                        Estado = registro.IdGrupoNavigation.IdModuloNavigation.Estado.ToString(), // Convierte `Estado` a string si es necesario
                        IdIdioma = registro.IdGrupoNavigation.IdModuloNavigation.IdIdioma,
                        IdNivel = registro.IdGrupoNavigation.IdModuloNavigation.IdNivel
                    };
                }

                // Mapear información de los estudiantes
                if (registro.IdEstudianteNavigation?.IdPersonaNavigation != null)
                {
                    registroDTO.Estudiante = new EstudianteDTO
                    {
                        IdEstudiante = registro.IdEstudianteNavigation.IdEstudiante,
                        IdPersona = registro.IdEstudianteNavigation.IdPersonaNavigation.IdPersona,
                        IdTipoAdmision = registro.IdEstudianteNavigation.IdTipoAdmision,
                        NombreCompleto = $"{registro.IdEstudianteNavigation.IdPersonaNavigation.Nombre} {registro.IdEstudianteNavigation.IdPersonaNavigation.Apellido}",
                        //NombreCompleto = registro.IdEstudianteNavigation.IdPersonaNavigation.NombreCompleto,
                        Username = registro.IdEstudianteNavigation.IdPersonaNavigation.IdUserNavigation?.UserName // Asignar el UserName del estudiante
                    };
                }

                return registroDTO;
            }).ToList();

            return registrosDTO;
        }
    }
}
