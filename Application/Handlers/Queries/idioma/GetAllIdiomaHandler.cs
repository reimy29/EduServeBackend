using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetAllIdiomasHandler : IRequestHandler<GetAllIdiomas, List<IdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllIdiomasHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<IdiomaDTO>> Handle(GetAllIdiomas request, CancellationToken cancellationToken)
        {
            var getIdiomas = await _context.Idioma
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var idiomas = _mapper.Map<List<IdiomaDTO>>(getIdiomas);
            return idiomas;
        }
    }
}
