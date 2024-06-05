using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Calificacion;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.calificacion
{
    public class GetRegistroHandler : IRequestHandler<GetRegistro, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        public GetRegistroHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<List<object>> Handle(GetRegistro request, CancellationToken cancellationToken)
        {
            var estadoEstudianteCalificacion = _mapper.Map<List<object>>(from ca in _context.Registro join mat in _context.Materia on ca.IdMateria equals mat.IdMateria
                                                                         join mod in _context.Modulo on mat.IdModulo equals mod.IdModulo
                                                                         where ca.CodEstudiante == request.CodEstudiante
                                                                         orderby ca.FechaInscrito
                                                                         select new { mat.IdMateria ,Materia = mat.Nombre, ca.Nota, Modulo = mod.Anio + "/" + mod.Semestre+"/" + mod.Mes });
            return Task.FromResult(estadoEstudianteCalificacion);
        }
    }
}
