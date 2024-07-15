using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Nivel;
using EduServer_Plataform.Application.Services.Queries.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.nivel
{
    public class GetAllNivelHandler : IRequestHandler<GetAllNiveles, List<NivelDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllNivelHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<NivelDTO>> Handle(GetAllNiveles request, CancellationToken cancellationToken)
        {
            var getNiveles = await _context.Nivel
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var niveles = _mapper.Map<List<NivelDTO>>(getNiveles);
            return niveles;
        }
    }
}
