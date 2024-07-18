using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.horario
{
    public class GetHorarioIdHandler : IRequestHandler<GetHorarioId, HorarioDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetHorarioIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<HorarioDTO> Handle(GetHorarioId request, CancellationToken cancellationToken)
        {
            var horario = (Horario)_httpContextAccessor.HttpContext.Items["Horario"];
            var horarioEncontrado = _mapper.Map<HorarioDTO>(horario);
            return horarioEncontrado;
        }
    }
}
