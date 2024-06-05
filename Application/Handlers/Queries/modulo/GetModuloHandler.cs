using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetModuloHandler : IRequestHandler<GetModulo, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetModuloHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetModulo request, CancellationToken cancellationToken)
        {
            var nombresDeCategorias = _mapper.Map<List<object>>(from p in _context.Modulo where p.Anio == request.Anio orderby p.Mes ascending select new { p.IdModulo, p.Mes, p.Semestre, p.Anio });
            return Task.FromResult(nombresDeCategorias);
        }
    }
}
