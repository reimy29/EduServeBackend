using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetModuloHandler : IRequestHandler<GetModuloById, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetModuloHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetModuloById request, CancellationToken cancellationToken)
        {
            var modulos = _context.Modulo
                              .Where(mo => mo.IdModulo == request.IdModulo)
                              .Select(mo => new
                              {
                                  mo.IdModulo,
                                  mo.Nombre,                              
                              }).ToList();

            var nombresDeCategorias = _mapper.Map<List<object>>(modulos);
            return Task.FromResult(nombresDeCategorias);
        }
    }
}
