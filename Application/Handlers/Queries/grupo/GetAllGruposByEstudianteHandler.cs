using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGruposByEstudianteHandler : IRequestHandler<GetAllGruposByEstudiante, List<GrupoDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllGruposByEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<GrupoDTO>> Handle(GetAllGruposByEstudiante request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Inscripcion
                .Where(i => i.IdEstudiante == request.IdEstudiante)
                .SelectMany(i => i.EleccionIdioma) // Obtener elecciones de idioma
                .Where(ei => ei.IdIdioma == request.IdIdioma) // Filtrar por ID de idioma
                .SelectMany(ei => ei.IdModuloNavigation.Grupo) // Obtener grupos asociados al módulo
                .Distinct() // Eliminar duplicados
                .OrderByDescending(g => g.CreadoEn) // Ordenar por fecha de creación descendente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<GrupoDTO>>(grupos);
        }
    }
}
