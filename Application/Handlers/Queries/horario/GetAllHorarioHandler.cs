using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Horario;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.horario
{
    public class GetAllHorarioHandler : IRequestHandler<GetAllHorario, List<HorarioDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllHorarioHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<HorarioDTO>> Handle(GetAllHorario request, CancellationToken cancellationToken)
        {
            var getHorarios = await _context.Horario
                                .Where(i => i.Habilitado == true)
                                .Include(h => h.IdDiaNavigation) // Include the Dia entity
                                .ToListAsync(cancellationToken);

            var horarios = _mapper.Map<List<HorarioDTO>>(getHorarios);
            return horarios;
        }
    }
}
