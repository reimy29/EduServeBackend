using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Queries.OrganizacionSocial;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.organizacionsocial
{
    public class GetAllOrganizacionSocialHandler : IRequestHandler<GetAllOrganizacionSocial, List<OrganizacionSocialDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllOrganizacionSocialHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<OrganizacionSocialDTO>> Handle(GetAllOrganizacionSocial request, CancellationToken cancellationToken)
        {
            var getorganizacionsocials = await _context.OrganizacionSocial
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var organizacionsocial = _mapper.Map<List<OrganizacionSocialDTO>>(getorganizacionsocials);
            return organizacionsocial;
        }
    }
}
