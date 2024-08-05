using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetAllRegistrosByFiltersHandler : IRequestHandler<GetAllRegistrosByFilters, List<RegistroDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllRegistrosByFiltersHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<RegistroDTO>> Handle(GetAllRegistrosByFilters request, CancellationToken cancellationToken)
        {
            var registros = await _context.Registro
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdModuloNavigation)
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdDocenteNavigation)
                .Include(r => r.IdEstudianteNavigation)
                .Where(r => r.IdGrupo == request.IdGrupo
                             && r.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                             && r.IdGrupoNavigation.IdModulo == request.IdModulo
                             && r.IdGrupoNavigation.IdDocente == request.IdDocente
                             && r.IdGrupoNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdModuloNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdDocenteNavigation.Habilitado == true
                             && r.IdEstudianteNavigation.Habilitado == true
                             && r.Estado == RegistroEstado.Progreso) // Filtrar por estado en progreso
                .OrderByDescending(r => r.FechaRegistro) // Ordenar por FechaRegistro descendente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<RegistroDTO>>(registros);
        }
    }
}
