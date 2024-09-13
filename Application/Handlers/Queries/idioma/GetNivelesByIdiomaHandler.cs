using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.idioma
{
    public class GetNivelesByIdiomaHandler : IRequestHandler<GetNivelesByIdioma, List<NivelDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetNivelesByIdiomaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<NivelDTO>> Handle(GetNivelesByIdioma request, CancellationToken cancellationToken)
        {
            var modulos = await _context.Modulo
            .Where(m => m.IdIdioma == request.IdIdioma)
            .Include(m => m.IdNivelNavigation) // Incluimos la navegación a Nivel
            .OrderByDescending(m => m.CreadoEn) // Ordenamos por fecha de creación descendente
            .ToListAsync(cancellationToken);

            // Seleccionamos los niveles de los módulos, asegurándonos de que sean únicos
            var getNiveles = modulos.Select(m => m.IdNivelNavigation).Distinct().ToList();

            // Mapeamos los niveles a DTOs
            var niveles = _mapper.Map<List<NivelDTO>>(getNiveles);

            return niveles;
        }
    }
}
