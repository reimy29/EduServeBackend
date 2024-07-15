using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Application.Services.Queries.Nivel;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using EduServer_Plataform.Models;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Queries.nivel
{
    public class GetNivelIdHandler : IRequestHandler<GetNivelId, NivelDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetNivelIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<NivelDTO> Handle(GetNivelId request, CancellationToken cancellationToken)
        {
            var nivel = (Nivel)_httpContextAccessor.HttpContext.Items["Nivel"];
            var nivelEncontrado = _mapper.Map<NivelDTO>(nivel);
            return nivelEncontrado;
        }
    }
}
