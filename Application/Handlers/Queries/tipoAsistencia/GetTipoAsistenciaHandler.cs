using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAsistencia;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.tipoAsistencia
{
    public class GetTipoAsistenciaHandler : IRequestHandler<GetTipoAsistencia, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetTipoAsistenciaHandler(eduserverContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetTipoAsistencia request, CancellationToken cancellationToken)
        {
            var resultado = _mapper.Map<List<object>>(from t in _context.Tipo select new { t.IdTipo, t.Descripcion });
            return Task.FromResult(resultado);
        }
    }
}
