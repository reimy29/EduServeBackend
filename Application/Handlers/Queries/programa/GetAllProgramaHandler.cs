using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programa
{
    public class GetAllProgramaHandler : IRequestHandler<GetAllPrograma, List<ProgramaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllProgramaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProgramaDTO>> Handle(GetAllPrograma request, CancellationToken cancellationToken)
        {
            var getprogramas = await _context.Programa
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var programas = _mapper.Map<List<ProgramaDTO>>(getprogramas);
            return programas;
        }
    }
}
