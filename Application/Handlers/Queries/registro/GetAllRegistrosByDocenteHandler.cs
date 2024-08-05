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
                .Include(r => r.IdGrupoNavigation)
                    .ThenInclude(g => g.IdDocenteNavigation)
                .Include(r => r.IdEstudianteNavigation)
                .Where(r => r.IdGrupoNavigation.IdModuloNavigation.IdIdioma == request.IdIdioma
                             && r.IdGrupoNavigation.IdDocente == request.IdDocente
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
