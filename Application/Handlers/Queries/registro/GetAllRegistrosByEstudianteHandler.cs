using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetAllRegistrosByEstudianteHandler : IRequestHandler<GetAllRegistrosByEstudiante, List<RegistroDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllRegistrosByEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<RegistroDTO>> Handle(GetAllRegistrosByEstudiante request, CancellationToken cancellationToken)
        {
            var registros = await _context.Registro
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdModuloNavigation)
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdDocenteNavigation)
                        .ThenInclude(d => d.IdPersonaNavigation)
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdTurnoNavigation)
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdModalidadNavigation)
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.HorarioGrupo)
                        .ThenInclude(hg => hg.IdHorarioNavigation)
                            .ThenInclude(h => h.IdDiaNavigation)
                .Include(r => r.IdEstudianteNavigation)
                    .ThenInclude(e => e.IdPersonaNavigation)
                .Where(r => r.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                            && r.IdEstudiante == request.IdEstudiante
                            && r.Estado == request.Estado
                            && r.IdGrupoNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdModuloNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true
                            && r.IdGrupoNavigation.IdDocenteNavigation.Habilitado == true
                            && r.IdEstudianteNavigation.Habilitado == true)
                .OrderByDescending(e => e.CreadoEn)
                .ToListAsync(cancellationToken);

            var listaRegistros = new List<RegistroDTO>();

            foreach (var registro in registros)
            {
                var estudiante = registro.IdEstudianteNavigation;
                var personaEstudiante = estudiante?.IdPersonaNavigation;
                var grupo = registro.IdGrupoNavigation;
                var docente = grupo?.IdDocenteNavigation;
                var personaDocente = docente?.IdPersonaNavigation;
                var turno = grupo?.IdTurnoNavigation;
                var modalidad = grupo?.IdModalidadNavigation;
                var horariosGrupo = grupo?.HorarioGrupo;
                var modulo = grupo?.IdModuloNavigation;

                var registroDTO = _mapper.Map<RegistroDTO>(registro);

                // Mapear información del estudiante
                if (personaEstudiante != null)
                {
                    registroDTO.Estudiante = new EstudianteDTO
                    {
                        IdEstudiante = estudiante.IdEstudiante,
                        IdPersona = personaEstudiante.IdPersona,
                        NombreCompleto = $"{personaEstudiante.Nombre} {personaEstudiante.Apellido}",
                        //NombreCompleto = personaEstudiante.NombreCompleto,
                    };
                }

                // Mapear información del grupo
                if (grupo != null)
                {
                    registroDTO.Grupo = _mapper.Map<GrupoDTO>(grupo);

                    // Mapear información del docente
                    if (personaDocente != null)
                    {
                        registroDTO.Grupo.Docente = new DocenteDTO
                        {
                            IdDocente = docente.IdDocente,
                            IdPersona = personaDocente.IdPersona,
                            NombreCompleto = $"{personaDocente.Nombre} {personaDocente.Apellido}",
                            //NombreCompleto = personaDocente.NombreCompleto,
                        };
                    }

                    // Mapear turno
                    if (turno != null)
                    {
                        registroDTO.Grupo.Turno = _mapper.Map<TurnoDTO>(turno);
                    }

                    // Mapear modalidad
                    if (modalidad != null)
                    {
                        registroDTO.Grupo.Modalidad = _mapper.Map<ModalidadDTO>(modalidad);
                    }

                    // Mapear horarios
                    if (horariosGrupo != null && horariosGrupo.Any())
                    {
                        registroDTO.Grupo.Horarios = horariosGrupo.Select(hg => new HorarioDTO
                        {
                            IdHorario = hg.IdHorarioNavigation?.IdHorario ?? Guid.Empty,
                            HoraInicio = hg.IdHorarioNavigation?.HoraInicio ?? TimeSpan.Zero,
                            HoraFin = hg.IdHorarioNavigation?.HoraFin ?? TimeSpan.Zero,
                            IdDia = hg.IdHorarioNavigation?.IdDia ?? Guid.Empty,
                            Dia = _mapper.Map<DiaDTO>(hg.IdHorarioNavigation?.IdDiaNavigation) // Mapea el día si está presente
                        }).ToList();
                    }
                    else
                    {
                        // Maneja el caso donde HorarioGrupo está vacío
                        registroDTO.Grupo.Horarios = new List<HorarioDTO>();
                    }

                    // Mapear modulo
                    if (modulo != null)
                    {
                        registroDTO.Grupo.Modulo = new ModuloDTO
                        {
                            IdModulo = modulo.IdModulo,
                            Nombre = modulo.Nombre,
                            Sigla = modulo.Sigla,
                            Estado = modulo.Estado.ToString(),
                            IdIdioma = modulo.IdIdioma,
                            IdNivel = modulo.IdNivel
                        };
                    }
                }

                listaRegistros.Add(registroDTO);
            }

            return listaRegistros;
        }
    }
}
