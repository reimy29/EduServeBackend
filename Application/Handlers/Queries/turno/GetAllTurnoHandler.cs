using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using EduServer_Plataform.Application.Services.Queries.Turno;

namespace EduServer_Plataform.Application.Handlers.Queries.turno
{
    public class GetAllTurnoHandler: IRequestHandler<GetAllTurnos, List<TurnoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllTurnoHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<TurnoDTO>> Handle(GetAllTurnos request, CancellationToken cancellationToken)
        {
            var getTurnos = await _context.Turno
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var turnos = _mapper.Map<List<TurnoDTO>>(getTurnos);
            return turnos;
        }
    }
}
