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
                        g.Habilitado)  // Filtrar por IdDocente, IdIdioma y Habilitado
            .ToListAsync(cancellationToken);

            return _mapper.Map<List<GrupoDTO>>(grupos);
        }
    }
}
