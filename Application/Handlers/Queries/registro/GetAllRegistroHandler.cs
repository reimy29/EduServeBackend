using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Application.Services.Queries.Registro;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetAllRegistroHandler : IRequestHandler<GetAllRegistros, List<RegistroDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllRegistroHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<RegistroDTO>> Handle(GetAllRegistros request, CancellationToken cancellationToken)
        {
            var getRegistros = await _context.Registro
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var registros = _mapper.Map<List<RegistroDTO>>(getRegistros);
            return registros;
        }
    }
}
