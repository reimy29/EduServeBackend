using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGrupoHandler : IRequestHandler<GetAllGrupo, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;

        public GetAllGrupoHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<List<GrupoDTO>> Handle(GetAllGrupo request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Grupo
                .Where(g => g.Habilitado == true)
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.IdModuloNavigation)
                .Include(g => g.IdModalidadNavigation)
                .Include(g => g.IdTurnoNavigation)
                .Include(g => g.HorarioGrupo)
                    .ThenInclude(hg => hg.IdHorarioNavigation)
                        .ThenInclude(h => h.IdDiaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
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
                        Nombre = persona.Nombre,
                        Apellido = persona.Apellido,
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
