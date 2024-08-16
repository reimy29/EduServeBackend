using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetAllModulosByIdiomaIdHandler : IRequestHandler<GetAllModulosByIdiomaId, List<ModuloDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllModulosByIdiomaIdHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ModuloDTO>> Handle(GetAllModulosByIdiomaId request, CancellationToken cancellationToken)
        {
            /*var modulos = await _context.Modulo
                .Where(m => m.IdIdioma == request.IdIdioma && m.Habilitado == true) 
                .OrderByDescending(e => e.CreadoEn)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ModuloDTO>>(modulos);*/
            var modulos = await _context.Modulo
            .Where(m => m.IdIdioma == request.IdIdioma && m.Habilitado == true)
            .Include(m => m.IdNivelNavigation) // Incluir el nivel
            .OrderByDescending(e => e.CreadoEn)
            .ToListAsync(cancellationToken);

            var listaModulos = new List<ModuloDTO>();

            foreach (var modulo in modulos)
            {
                var moduloDTO = _mapper.Map<ModuloDTO>(modulo);
                if (modulo.IdNivelNavigation != null)
                {
                    moduloDTO.Nivel = _mapper.Map<NivelDTO>(modulo.IdNivelNavigation);
                }
                listaModulos.Add(moduloDTO);
            }
            return listaModulos;
        }
    }
}
