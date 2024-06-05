using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Calificacion;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetRegistroEstudianteHandler : IRequestHandler<GetRegistroEstudiante, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        public GetRegistroEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<List<object>> Handle(GetRegistroEstudiante request, CancellationToken cancellationToken)
        {
            var estadoEstudianteCalificacion = _mapper.Map<List<object>>(from reg in _context.Registro
                                                                         join est in _context.Estudiante on reg.CodEstudiante equals est.CodEstudiante
                                                                         join per in _context.Persona on est.IdPersona equals per.IdPersona
                                                                         where reg.IdMateria == request.idMateria
                                                                         select new { reg.IdRegistro, reg.CodEstudiante, NombreEstudiante = per.NombreCompleto});
            return Task.FromResult(estadoEstudianteCalificacion);
        }
    }
}
