using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoadmision
{
    public class GetTipoAdmisionIdHandler : IRequestHandler<GetTipoAdmisionId, TipoAdmisionDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetTipoAdmisionIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<TipoAdmisionDTO> Handle(GetTipoAdmisionId request, CancellationToken cancellationToken)
        {
            var tipoadmision = (TipoAdmision)_httpContextAccessor.HttpContext.Items["TipoAdmision"];
            var tipoadmisionEncontrado = _mapper.Map<TipoAdmisionDTO>(tipoadmision);
            return tipoadmisionEncontrado;
        }

    }
}
