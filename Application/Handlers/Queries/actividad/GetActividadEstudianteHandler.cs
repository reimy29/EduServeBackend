using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Actividad;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.actividad
{
    public class GetActividadEstudianteHandler : IRequestHandler<GetActividadMateriaEstudiante, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetActividadEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetActividadMateriaEstudiante request, CancellationToken cancellationToken)
        {
            var ActividadEstudiante = _mapper.Map<List<object>>(from ra in _context.RegistroActividad
                                                               join act in _context.Actividad on ra.IdActividad equals act.IdActividad
                                                               join reg in _context.Registro on ra.IdRegistro equals reg.IdRegistro
                                                               join est in _context.Estudiante on reg.CodEstudiante equals est.CodEstudiante
                                                               join p in _context.Persona on est.IdPersona equals p.IdPersona
                                                               where reg.IdMateria == request.IdMateria && reg.CodEstudiante == request.CodEstudiante
                                                               select new { act.Nombre, act.Descripcion, act.Ponderacion, act.Nota });
            return Task.FromResult(ActividadEstudiante);
        }
    }
}
