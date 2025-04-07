using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.PlazoNotas;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.plazonotas
{
    public class GetPlazoNotasIdHandler : IRequestHandler<GetPlazoNotasId, PlazoNotasDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPlazoNotasIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PlazoNotasDTO> Handle(GetPlazoNotasId request, CancellationToken cancellationToken)
        {
            var plazonotas = (PlazoNotas)_httpContextAccessor.HttpContext.Items["PlazoNotas"];
            var plazonotasEncontrado = _mapper.Map<PlazoNotasDTO>(plazonotas);
            return plazonotasEncontrado;
        }
    }
}
