using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pais
{
    public class GetAllPaisHandler : IRequestHandler<GetAllPais, List<PaisDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllPaisHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PaisDTO>> Handle(GetAllPais request, CancellationToken cancellationToken)
        {
            var getPais = await _context.Pais
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var pais = _mapper.Map<List<PaisDTO>>(getPais);
            return pais;
        }
    }
}
