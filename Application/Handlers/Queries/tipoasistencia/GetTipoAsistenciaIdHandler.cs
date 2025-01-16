using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoasistencia
{
    public class GetTipoAsistenciaIdHandler : IRequestHandler<GetTipoAsistenciaId, TipoAsistenciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetTipoAsistenciaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<TipoAsistenciaDTO> Handle(GetTipoAsistenciaId request, CancellationToken cancellationToken)
        {
            var tipoasistencia = (TipoAsistencia)_httpContextAccessor.HttpContext.Items["TipoAsistencia"];
            var tipoasistenciaEncontrado = _mapper.Map<TipoAsistenciaDTO>(tipoasistencia);
            return tipoasistenciaEncontrado;
        }
    }
}
