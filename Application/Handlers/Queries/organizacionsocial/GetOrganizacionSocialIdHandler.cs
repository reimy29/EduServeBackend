using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.organizacionsocial
{
    public class GetOrganizacionSocialIdHandler : IRequestHandler<GetOrganizacionSocialId, OrganizacionSocialDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetOrganizacionSocialIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<OrganizacionSocialDTO> Handle(GetOrganizacionSocialId request, CancellationToken cancellationToken)
        {
            var organizacionsocial = (OrganizacionSocial)_httpContextAccessor.HttpContext.Items["OrganizacionSocial"];
            var organizacionsocialEncontrado = _mapper.Map<OrganizacionSocialDTO>(organizacionsocial);
            return organizacionsocialEncontrado;
        }
    }
}
