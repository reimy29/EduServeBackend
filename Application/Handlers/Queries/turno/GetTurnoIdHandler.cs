using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Application.Services.Queries.Turno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Turno;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.turno
{
    public class GetTurnoIdHandler : IRequestHandler<GetTurnoId, TurnoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetTurnoIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<TurnoDTO> Handle(GetTurnoId request, CancellationToken cancellationToken)
        {
            var turno = (Turno)_httpContextAccessor.HttpContext.Items["Turno"];
            var turnoActualizado = _mapper.Map<TurnoDTO>(turno);
            return turnoActualizado;
        }
    }
}
