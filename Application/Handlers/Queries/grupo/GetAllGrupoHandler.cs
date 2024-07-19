using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGrupoHandler : IRequestHandler<GetAllGrupo, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllGrupoHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GrupoDTO>> Handle(GetAllGrupo request, CancellationToken cancellationToken)
        {
            var getgrupos = await _context.Grupo
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var grupos = _mapper.Map<List<GrupoDTO>>(getgrupos);
            return grupos;
        }
    }
}
