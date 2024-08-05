using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programa
{
    public class GetAllProgramasByIdiomaIdHandler : IRequestHandler<GetAllProgramasByIdiomaId, List<ProgramaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllProgramasByIdiomaIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ProgramaDTO>> Handle(GetAllProgramasByIdiomaId request, CancellationToken cancellationToken)
        {
            var programas = await _context.ProgramaIdioma
                .Where(pi => pi.IdIdioma == request.IdIdioma
                             && pi.Habilitado == true // Filtra por ProgramaIdioma habilitado
                             && pi.IdProgramaNavigation.Habilitado == true) // Filtra por Programa habilitado
                .Include(pi => pi.IdProgramaNavigation) // Include the Programa navigation property
                .Select(pi => pi.IdProgramaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ProgramaDTO>>(programas);
        }
    }
}
