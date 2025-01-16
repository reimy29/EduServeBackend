using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Asistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.asistencia
{
    public class GetAsistenciaIdHandler : IRequestHandler<GetAsistenciaId, AsistenciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetAsistenciaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<AsistenciaDTO> Handle(GetAsistenciaId request, CancellationToken cancellationToken)
        {
            var asistencia = (Asistencia)_httpContextAccessor.HttpContext.Items["Asistencia"];
            var asistenciaEncontrado = _mapper.Map<AsistenciaDTO>(asistencia);
            return asistenciaEncontrado;
        }
    }
}
