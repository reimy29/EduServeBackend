using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Inscripcion;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.inscripcion
{
    public class GetAllInscripcionHandler : IRequestHandler<GetAllInscripcion, List<InscripcionDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllInscripcionHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<InscripcionDTO>> Handle(GetAllInscripcion request, CancellationToken cancellationToken)
        {
            var getInscripcion = await _context.Inscripcion
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var inscripcions = _mapper.Map<List<InscripcionDTO>>(getInscripcion);
            return inscripcions;
        }
    }
}
