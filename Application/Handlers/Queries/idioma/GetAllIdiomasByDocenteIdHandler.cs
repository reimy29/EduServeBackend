using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using EduServer_Plataform.Application.Services.Queries.Idioma;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetAllIdiomasByDocenteIdHandler : IRequestHandler<GetAllIdiomasByDocenteId, List<IdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllIdiomasByDocenteIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<IdiomaDTO>> Handle(GetAllIdiomasByDocenteId request, CancellationToken cancellationToken)
        {
            var idiomas = await _context.DocenteIdioma
                .Where(di => di.IdDocente == request.IdDocente && di.Habilitado == true)
                .Include(di => di.IdIdiomaNavigation) // Incluye la propiedad de navegación Idioma
                .Select(di => di.IdIdiomaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<IdiomaDTO>>(idiomas);
        }
    }
}
