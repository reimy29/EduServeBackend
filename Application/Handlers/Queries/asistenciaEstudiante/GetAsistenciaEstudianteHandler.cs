using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.AsistenciaEstudiante;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.asistenciaEstudiante
{
    public class GetAsistenciaEstudianteHandler : IRequestHandler<GetAsistenciaEstudiante, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        public GetAsistenciaEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetAsistenciaEstudiante request, CancellationToken cancellationToken)
        {
            var asistenciaEst = _mapper.Map<List<object>>(from ae in _context.AsistenciaEstudiante
                                                                         join t in _context.Tipo on ae.IdTipo equals t.IdTipo
                                                                         join e in _context.Estudiante on ae.CodEstudiante equals e.CodEstudiante
                                                                         join p in _context.Persona on e.IdPersona equals p.IdPersona
                                                                         where ae.IdMateria == request.IdMateria && ae.CodDocente == request.CodDocente
                                                                         group ae by new { t.Descripcion,p.NombreCompleto } into g
                                                                         select new { g.Key.NombreCompleto, Tipo = g.Key.Descripcion, Cantidad = g.Count() });
            return Task.FromResult(asistenciaEst);
        }
    }
}
