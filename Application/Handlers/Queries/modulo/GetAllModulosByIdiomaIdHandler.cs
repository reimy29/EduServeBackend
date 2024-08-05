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
            Console.WriteLine("idioma: ", request.IdIdioma);
            var modulos = await _context.Modulo
                .Where(m => m.IdIdioma == request.IdIdioma && m.Habilitado == true) // Filtra por Idioma y módulos habilitados
                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ModuloDTO>>(modulos);
        }
    }
}
