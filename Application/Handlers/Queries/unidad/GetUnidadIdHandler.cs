using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.unidad
{
    public class GetUnidadIdHandler : IRequestHandler<GetUnidadId, UnidadDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetUnidadIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<UnidadDTO> Handle(GetUnidadId request, CancellationToken cancellationToken)
        {
            var unidad = (Unidad)_httpContextAccessor.HttpContext.Items["Unidad"];
            var unidadEncontrado = _mapper.Map<UnidadDTO>(unidad);
            return unidadEncontrado;
        }
    }
}
