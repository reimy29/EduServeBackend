using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Asistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.asistencia
{
    public class GetAllAsistenciaHandler : IRequestHandler<GetAllAsistencia, List<AsistenciaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllAsistenciaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<AsistenciaDTO>> Handle(GetAllAsistencia request, CancellationToken cancellationToken)
        {
            var getasistencias = await _context.Asistencia
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn)
                                .ToListAsync(cancellationToken);
            var asistencias = _mapper.Map<List<AsistenciaDTO>>(getasistencias);
            return asistencias;
        }
    }
}
