using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetAllModulosHandler: IRequestHandler<GetAllModulos, List<ModuloDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllModulosHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ModuloDTO>> Handle(GetAllModulos request, CancellationToken cancellationToken)
        {
            var getModulos = await _context.Modulo
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var modulos = _mapper.Map<List<ModuloDTO>>(getModulos);
            return modulos;
        }
    }
}
