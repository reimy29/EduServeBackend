using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetAllModulosByNivelAndIdiomaHandler : IRequestHandler<GetAllModulosByNivelAndIdioma, List<ModuloDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllModulosByNivelAndIdiomaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ModuloDTO>> Handle(GetAllModulosByNivelAndIdioma request, CancellationToken cancellationToken)
        {
            var modulos = await _context.Modulo
                .Where(m => m.IdNivel == request.IdNivel && m.IdIdioma == request.IdIdioma)
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ModuloDTO>>(modulos);
        }
    }
}
