using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.docente
{
    public class GetAllDocentesByIdiomaIdHandler : IRequestHandler<GetAllDocentesByIdiomaId, List<DocenteDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllDocentesByIdiomaIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<DocenteDTO>> Handle(GetAllDocentesByIdiomaId request, CancellationToken cancellationToken)
        {
            var docentes = await _context.DocenteIdioma
                .Where(di => di.IdIdioma == request.IdIdioma
                             && di.Habilitado
                             && di.IdDocenteNavigation.Habilitado)
                .Include(di => di.IdDocenteNavigation)
                .ThenInclude(d => d.IdPersonaNavigation)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .Select(di => new DocenteDTO
                {
                    IdDocente = di.IdDocenteNavigation.IdDocente,
                    IdPersona = di.IdDocenteNavigation.IdPersona,
                    Cv = di.IdDocenteNavigation.Cv,
                    // Concatenamos Nombre y Apellido para formar el NombreCompleto
                    NombreCompleto = $"{di.IdDocenteNavigation.IdPersonaNavigation.Nombre} {di.IdDocenteNavigation.IdPersonaNavigation.Apellido}"
                    //NombreCompleto = di.IdDocenteNavigation.IdPersonaNavigation.NombreCompleto
                })
                .ToListAsync(cancellationToken);

            return docentes;
        }
    }
}
