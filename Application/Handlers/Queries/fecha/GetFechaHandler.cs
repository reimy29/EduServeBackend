using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Fecha;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.fecha
{
    public class GetFechaHandler : IRequestHandler<GetFecha, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetFechaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<object>> Handle(GetFecha request, CancellationToken cancellationToken)
        {
            var nombresDeCategorias = _mapper.Map<List<object>>(from p in _context.Fecha select new { p.IdFecha, p.Anio, p.Semestre,p.Modulo });
            return nombresDeCategorias;
        }
    }
}
