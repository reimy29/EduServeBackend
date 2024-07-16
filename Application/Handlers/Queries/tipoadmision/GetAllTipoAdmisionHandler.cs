using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoadmision
{
    public class GetAllTipoAdmisionHandler : IRequestHandler<GetAllTipoAdmision, List<TipoAdmisionDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllTipoAdmisionHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TipoAdmisionDTO>> Handle(GetAllTipoAdmision request, CancellationToken cancellationToken)
        {
            var gettipoadmisions = await _context.TipoAdmision
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var tipoadmisions = _mapper.Map<List<TipoAdmisionDTO>>(gettipoadmisions);
            return tipoadmisions;
        }
    }
}
