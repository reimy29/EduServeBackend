using AutoMapper;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Application.Services.Queries.PlazoNotas;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.plazonotas
{
    public class GetAllPlazoNotasHandler : IRequestHandler<GetAllPlazoNotas, List<PlazoNotasDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllPlazoNotasHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PlazoNotasDTO>> Handle(GetAllPlazoNotas request, CancellationToken cancellationToken)
        {
            var getplazonotas = await _context.PlazoNotas
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn)
                                .ToListAsync(cancellationToken);
            var plazonotas = _mapper.Map<List<PlazoNotasDTO>>(getplazonotas);
            return plazonotas;
        }
    }
}
