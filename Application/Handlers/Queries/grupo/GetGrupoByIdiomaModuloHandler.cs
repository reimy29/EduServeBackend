using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetGrupoByIdiomaModuloHandler : IRequestHandler<GetGrupoByIdiomaModulo, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetGrupoByIdiomaModuloHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<GrupoDTO>> Handle(GetGrupoByIdiomaModulo request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.IdModuloNavigation)
                .Include(g => g.IdTurnoNavigation)
                .Include(g => g.IdModalidadNavigation)
                .Where(g => g.IdModuloNavigation.IdIdioma == request.IdIdioma
                            && g.IdModulo == request.IdModulo
                            && g.Habilitado == true)
                .ToListAsync(cancellationToken);

            var listaGrupos = new List<GrupoDTO>();

            foreach (var grupo in grupos)
            {
                var grupoDTO = _mapper.Map<GrupoDTO>(grupo);

                if (grupo.IdDocenteNavigation != null)
                {
                    grupoDTO.Docente = new DocenteDTO
                    {
                        IdDocente = grupo.IdDocenteNavigation.IdDocente,
                        IdPersona = grupo.IdDocenteNavigation.IdPersona,
                        NombreCompleto = $"{grupo.IdDocenteNavigation.IdPersonaNavigation.Nombre} {grupo.IdDocenteNavigation.IdPersonaNavigation.Apellido}",
                        //NombreCompleto = grupo.IdDocenteNavigation.IdPersonaNavigation.NombreCompleto,
                        Cv = grupo.IdDocenteNavigation.Cv
                    };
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

                listaGrupos.Add(grupoDTO);
            }

            return listaGrupos;
        }
    }
}
