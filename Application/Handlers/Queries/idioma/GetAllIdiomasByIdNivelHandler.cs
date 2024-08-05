using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetAllIdiomasByIdNivelHandler : IRequestHandler<GetAllIdiomasByIdNivel, List<IdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllIdiomasByIdNivelHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<IdiomaDTO>> Handle(GetAllIdiomasByIdNivel request, CancellationToken cancellationToken)
        {
            var modulos = await _context.Modulo
                .Where(m => m.IdNivel == request.IdNivel && m.IdIdiomaNavigation.Habilitado == true)
                .Include(m => m.IdIdiomaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            var getIdiomas = modulos.Select(m => m.IdIdiomaNavigation).Distinct().ToList();
            var idiomas = _mapper.Map<List<IdiomaDTO>>(getIdiomas);
            return idiomas;
        }
    }
}
