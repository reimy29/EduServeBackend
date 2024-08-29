using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGruposByNivelModuloIdiomaHandler : IRequestHandler<GetAllGruposByNivelModuloIdioma, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllGruposByNivelModuloIdiomaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GrupoDTO>> Handle(GetAllGruposByNivelModuloIdioma request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.IdModuloNavigation)
                    .ThenInclude(m => m.IdNivelNavigation)
                .Include(g => g.IdModuloNavigation)
                    .ThenInclude(m => m.IdIdiomaNavigation)
                .Include(g => g.IdTurnoNavigation)
                .Include(g => g.IdModalidadNavigation)
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation)
                        .ThenInclude(h => h.IdDiaNavigation)
                .Where(g => g.IdModulo == request.IdModulo
                            && g.IdModuloNavigation.IdNivel == request.IdNivel
                            && g.IdModuloNavigation.IdIdioma == request.IdIdioma
                            && g.Habilitado == true
                            && g.IdModuloNavigation.Habilitado == true
                            && g.IdModuloNavigation.IdNivelNavigation.Habilitado == true
                            && g.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true)
                .ToListAsync(cancellationToken);

            var listaGrupos = new List<GrupoDTO>();

            foreach (var grupo in grupos)
            {
                var docente = grupo.IdDocenteNavigation;
                var persona = docente?.IdPersonaNavigation;

                var grupoDTO = _mapper.Map<GrupoDTO>(grupo);

                if (persona != null)
                {
                    var docenteDTO = new DocenteDTO
                    {
                        IdDocente = docente.IdDocente,
                        IdPersona = persona.IdPersona,
                        Cv = docente.Cv,
                        NombreCompleto = $"{persona.Nombre} {persona.Apellido}",
                        //NombreCompleto = persona.NombreCompleto,
                    };

                    grupoDTO.Docente = docenteDTO;
                }

                if (grupo.IdModuloNavigation != null)
                {
                    grupoDTO.Modulo = _mapper.Map<ModuloDTO>(grupo.IdModuloNavigation);
                }

                if (grupo.IdModalidadNavigation != null)
                {
                    grupoDTO.Modalidad = _mapper.Map<ModalidadDTO>(grupo.IdModalidadNavigation);
                }

                if (grupo.IdTurnoNavigation != null)
                {
                    grupoDTO.Turno = _mapper.Map<TurnoDTO>(grupo.IdTurnoNavigation);
                }

                if (grupo.HorarioGrupo != null)
                {
                    grupoDTO.Horarios = new List<HorarioDTO>();

                    foreach (var horarioGrupo in grupo.HorarioGrupo)
                    {
                        if (horarioGrupo.IdHorarioNavigation != null)
                        {
                            var horarioDTO = _mapper.Map<HorarioDTO>(horarioGrupo.IdHorarioNavigation);

                            if (horarioGrupo.IdHorarioNavigation.IdDiaNavigation != null)
                            {
                                horarioDTO.Dia = _mapper.Map<DiaDTO>(horarioGrupo.IdHorarioNavigation.IdDiaNavigation);
                            }

                            grupoDTO.Horarios.Add(horarioDTO);
                        }
                    }
                }

                listaGrupos.Add(grupoDTO);
            }
            return listaGrupos;
        }
    }
}
