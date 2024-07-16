using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.provincia
{
    public class GetProvinciaIdHandler : IRequestHandler<GetProvinciaId, ProvinciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetProvinciaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ProvinciaDTO> Handle(GetProvinciaId request, CancellationToken cancellationToken)
        {
            var provincia = (Provincia)_httpContextAccessor.HttpContext.Items["Provincia"];
            var provinciaEncontrado = _mapper.Map<ProvinciaDTO>(provincia);
            return provinciaEncontrado;
        }
    }
}
