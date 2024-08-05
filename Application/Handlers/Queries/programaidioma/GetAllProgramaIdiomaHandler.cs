using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programaidioma
{
    public class GetAllProgramaIdiomaHandler : IRequestHandler<GetAllProgramaIdioma, List<ProgramaIdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllProgramaIdiomaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProgramaIdiomaDTO>> Handle(GetAllProgramaIdioma request, CancellationToken cancellationToken)
        {
            var getprogramaidiomas = await _context.ProgramaIdioma
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var programaidiomas = _mapper.Map<List<ProgramaIdiomaDTO>>(getprogramaidiomas);
            return programaidiomas;
        }
    }
}
