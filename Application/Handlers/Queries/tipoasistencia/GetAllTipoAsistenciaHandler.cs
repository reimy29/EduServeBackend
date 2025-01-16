using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoasistencia
{
    public class GetAllTipoAsistenciaHandler : IRequestHandler<GetAllTipoAsistencia, List<TipoAsistenciaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllTipoAsistenciaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<TipoAsistenciaDTO>> Handle(GetAllTipoAsistencia request, CancellationToken cancellationToken)
        {
            var gettipoasistencias = await _context.TipoAsistencia
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn)
                                .ToListAsync(cancellationToken);
            var tipoasistencias = _mapper.Map<List<TipoAsistenciaDTO>>(gettipoasistencias);
            return tipoasistencias;
        }
    }
}
