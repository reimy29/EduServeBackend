using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.HorarioGrupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.horariogrupo
{
    public class GetHorarioGrupoIdHandler : IRequestHandler<GetHorarioGrupoId, HorarioGrupoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetHorarioGrupoIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<HorarioGrupoDTO> Handle(GetHorarioGrupoId request, CancellationToken cancellationToken)
        {
            var horariogrupo = (HorarioGrupo)_httpContextAccessor.HttpContext.Items["HorarioGrupo"];
            var horariogrupoEncontrado = _mapper.Map<HorarioGrupoDTO>(horariogrupo);
            return horariogrupoEncontrado;
        }
    }
}
