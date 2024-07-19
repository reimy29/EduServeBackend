using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetGrupoIdHandler : IRequestHandler<GetGrupoId, GrupoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetGrupoIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<GrupoDTO> Handle(GetGrupoId request, CancellationToken cancellationToken)
        {
            var grupo = (Grupo)_httpContextAccessor.HttpContext.Items["Grupo"];
            var grupoEncontrado = _mapper.Map<GrupoDTO>(grupo);
            return grupoEncontrado;
        }
    }
}
