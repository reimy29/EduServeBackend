using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetAllIdiomasByEstudianteIdHandler : IRequestHandler<GetAllIdiomasByEstudianteId, List<IdiomaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllIdiomasByEstudianteIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<IdiomaDTO>> Handle(GetAllIdiomasByEstudianteId request, CancellationToken cancellationToken)
        {
            var idiomas = await _context.EleccionIdioma
                .Where(ei => ei.IdInscripcionNavigation.IdEstudiante == request.IdEstudiante)
                .Include(ei => ei.IdIdiomaNavigation) // Incluir la propiedad de navegación Idioma
                .Select(ei => ei.IdIdiomaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<IdiomaDTO>>(idiomas);
        }
    }
}
