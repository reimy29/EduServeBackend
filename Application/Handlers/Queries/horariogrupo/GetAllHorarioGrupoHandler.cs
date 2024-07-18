using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.HorarioGrupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;


namespace EduServer_Plataform.Application.Handlers.Queries.horariogrupo
{
    public class GetAllHorarioGrupoHandler : IRequestHandler<GetAllHorarioGrupo, List<HorarioGrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllHorarioGrupoHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<HorarioGrupoDTO>> Handle(GetAllHorarioGrupo request, CancellationToken cancellationToken)
        {
            var gethorariogrupos = await _context.HorarioGrupo
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var horariogrupos = _mapper.Map<List<HorarioGrupoDTO>>(gethorariogrupos);
            return horariogrupos;
        }
    }
}
