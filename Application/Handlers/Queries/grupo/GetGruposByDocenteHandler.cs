using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using AutoMapper;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetGruposByDocenteHandler : IRequestHandler<GetGruposByDocente, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetGruposByDocenteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<GrupoDTO>> Handle(GetGruposByDocente request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Grupo
                .Include(g => g.IdTurnoNavigation)
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.IdModuloNavigation)
                    .ThenInclude(m => m.IdIdiomaNavigation)
                .Include(g => g.IdModalidadNavigation)
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation)
                        .ThenInclude(h => h.IdDiaNavigation)
                .Where(g => g.IdDocente == request.IdDocente &&
                            g.IdModuloNavigation.IdIdioma == request.IdIdioma &&
                            g.Habilitado)
                .ToListAsync(cancellationToken);

            var listaGrupos = new List<GrupoDTO>();

            foreach (var grupo in grupos)
            {
                var grupoDTO = _mapper.Map<GrupoDTO>(grupo);

                // Mapear información del docente
                if (grupo.IdDocenteNavigation != null)
                {
                    var docente = grupo.IdDocenteNavigation;
                    var personaDocente = docente.IdPersonaNavigation;

                    grupoDTO.Docente = new DocenteDTO
                    {
                        IdDocente = docente.IdDocente,
                        IdPersona = personaDocente?.IdPersona ?? Guid.Empty,
                        NombreCompleto = $"{personaDocente.Nombre} {personaDocente.Apellido}"
                        //NombreCompleto = personaDocente.NombreCompleto
                    };
                }

                // Mapear información del módulo
                if (grupo.IdModuloNavigation != null)
                {
                    var modulo = grupo.IdModuloNavigation;
                    var idioma = modulo.IdIdiomaNavigation;

                    grupoDTO.Modulo = new ModuloDTO
                    {
                        IdModulo = modulo.IdModulo,
                        Nombre = modulo.Nombre,
                        Sigla = modulo.Sigla,
                        Estado = modulo.Estado.ToString(),
                        IdIdioma = modulo.IdIdioma,
                        IdNivel = modulo.IdNivel,
                        Idioma = new IdiomaDTO
                        {
                            IdIdioma = idioma.IdIdioma,
                            Nombre = idioma.Nombre,
                            Sigla = idioma.Sigla
                            // Aquí no incluimos Estado porque no existe en IdiomaDTO
                        }
                    };
                }

                // Mapear información de modalidad
                if (grupo.IdModalidadNavigation != null)
                {
                    var modalidad = grupo.IdModalidadNavigation;

                    grupoDTO.Modalidad = new ModalidadDTO
                    {
                        IdModalidad = modalidad.IdModalidad,
                        Nombre = modalidad.Nombre,
                    };
                }

                // Mapear información de turno
                if (grupo.IdTurnoNavigation != null)
                {
                    var turno = grupo.IdTurnoNavigation;

                    grupoDTO.Turno = new TurnoDTO
                    {
                        IdTurno = turno.IdTurno,
                        Nombre = turno.Nombre
                    };
                }

                // Mapear horarios
                if (grupo.HorarioGrupo != null && grupo.HorarioGrupo.Any())
                {
                    grupoDTO.Horarios = grupo.HorarioGrupo.Select(hg => new HorarioDTO
                    {
                        IdHorario = hg.IdHorarioNavigation?.IdHorario ?? Guid.Empty,
                        HoraInicio = hg.IdHorarioNavigation?.HoraInicio ?? TimeSpan.Zero,
                        HoraFin = hg.IdHorarioNavigation?.HoraFin ?? TimeSpan.Zero,
                        IdDia = hg.IdHorarioNavigation?.IdDia ?? Guid.Empty,
                        Dia = _mapper.Map<DiaDTO>(hg.IdHorarioNavigation?.IdDiaNavigation)
                    }).ToList();
                }
                else
                {
                    grupoDTO.Horarios = new List<HorarioDTO>();
                }

                listaGrupos.Add(grupoDTO);
            }

            return listaGrupos;
        }
    }
}
