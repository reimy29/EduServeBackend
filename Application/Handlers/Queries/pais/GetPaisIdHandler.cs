using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.pais
{
    public class GetPaisIdHandler : IRequestHandler<GetPaisId, PaisDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPaisIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor) 
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PaisDTO> Handle(GetPaisId request, CancellationToken cancellationToken)
        {
            var pais = (Pais)_httpContextAccessor.HttpContext.Items["Pais"];
            var paisEncontrado = _mapper.Map<PaisDTO>(pais);
            return paisEncontrado;
        }
    }
}
