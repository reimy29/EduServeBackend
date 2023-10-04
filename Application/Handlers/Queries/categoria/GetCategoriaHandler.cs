using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Categoria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.categoria
{
    public class GetCategoriaHandler:IRequestHandler<GetCategoria, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetCategoriaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<object>> Handle(GetCategoria request, CancellationToken cancellationToken)
        {
            var nombresDeCategorias = _mapper.Map<List<object>>( from p in _context.Categoria select new { p.IdCategoria, p.Nombre });
            return nombresDeCategorias;
        }
    }
}
