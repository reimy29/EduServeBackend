using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;


namespace EduServer_Plataform.Application.Handlers.Queries.unidad
{
    public class GetAllUnidadHandler : IRequestHandler<GetAllUnidad, List<UnidadDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllUnidadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<UnidadDTO>> Handle(GetAllUnidad request, CancellationToken cancellationToken)
        {
            var getunidades = await _context.Unidad
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var unidades = _mapper.Map<List<UnidadDTO>>(getunidades);
            return unidades;
        }
    }
}
