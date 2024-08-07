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
            .Include(g => g.IdModuloNavigation)
                .ThenInclude(m => m.IdNivelNavigation)
            .Include(g => g.IdModuloNavigation)
                .ThenInclude(m => m.IdIdiomaNavigation)
            .Include(g => g.IdTurnoNavigation)
            .Include(g => g.IdModalidadNavigation)
            .Include(g => g.IdDocenteNavigation)
                .ThenInclude(d => d.IdPersonaNavigation)  // Assuming you want to include person details as well
            .Where(g => g.IdModulo == request.IdModulo
                        && g.IdModuloNavigation.IdNivel == request.IdNivel
                        && g.IdModuloNavigation.IdIdioma == request.IdIdioma
                        && g.Habilitado == true
                        && g.IdModuloNavigation.Habilitado == true
                        && g.IdModuloNavigation.IdNivelNavigation.Habilitado == true
                        && g.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true)
            .ToListAsync(cancellationToken);

            return _mapper.Map<List<GrupoDTO>>(grupos);
        }
    }
}
