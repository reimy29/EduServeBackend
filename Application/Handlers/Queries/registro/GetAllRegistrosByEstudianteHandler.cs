using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using EduServer_Plataform.Domain.Models;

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
                .Include(r => r.IdEstudianteNavigation)
                .Where(r => r.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                             && r.IdEstudiante == request.IdEstudiante
                             && r.Estado == request.Estado // Utiliza el nuevo parámetro
                             && r.IdGrupoNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdModuloNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdModuloNavigation.IdIdiomaNavigation.Habilitado == true
                             && r.IdGrupoNavigation.IdDocenteNavigation.Habilitado == true
                             && r.IdEstudianteNavigation.Habilitado == true)
                .OrderByDescending(e => e.CreadoEn) // Orden descendente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<RegistroDTO>>(registros);
        }
    }
}
