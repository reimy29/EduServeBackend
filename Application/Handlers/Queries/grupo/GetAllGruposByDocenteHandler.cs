using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using AutoMapper;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGruposByDocenteHandler : IRequestHandler<GetAllGruposByDocente, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllGruposByDocenteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GrupoDTO>> Handle(GetAllGruposByDocente request, CancellationToken cancellationToken)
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
                .Where(g => g.IdDocente == request.IdDocente && g.Habilitado)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<GrupoDTO>>(grupos);
        }
    }
}
