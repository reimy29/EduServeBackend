using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Queries.EleccionIdioma;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.eleccionidioma
{
    public class GetAllEleccionIdiomaHanlder : IRequestHandler<GetAllEleccionIdioma, List<EleccionIdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllEleccionIdiomaHanlder(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<EleccionIdiomaDTO>> Handle(GetAllEleccionIdioma request, CancellationToken cancellationToken)
        {
            var geteleccionidiomas = await _context.EleccionIdioma
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var eleccionidiomas = _mapper.Map<List<EleccionIdiomaDTO>>(geteleccionidiomas);
            return eleccionidiomas;
        }
    }
}
