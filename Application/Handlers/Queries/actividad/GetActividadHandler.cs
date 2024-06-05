using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Actividad;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.actividad
{
    public class GetActividadHandler : IRequestHandler<GetActividadMateriaDocente, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetActividadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetActividadMateriaDocente request, CancellationToken cancellationToken)
        {
            var nombresDeActividad = _mapper.Map<List<object>>(from dm in _context.DocenteMateria
                                                               join doc in _context.Docente on dm.CodDocente equals doc.CodDocente
                                                               join p in _context.Persona on doc.IdPersona equals p.IdPersona
                                                               join mat in _context.Materia on dm.IdMateria equals mat.IdMateria
                                                               join reg in _context.Registro on mat.IdMateria equals reg.IdMateria
                                                               join est in _context.Estudiante on reg.CodEstudiante equals est.CodEstudiante
                                                               join ra in _context.RegistroActividad on reg.IdRegistro equals ra.IdRegistro
                                                               join act in _context.Actividad on ra.IdActividad equals act.IdActividad
                                                               where dm.IdMateria == request.IdMateria && dm.CodDocente == request.CodDoc
                                                               select new { act.IdActividad, act.Nombre, act.Descripcion, act.Ponderacion, act.Nota, est.CodEstudiante, p.NombreCompleto});
            return Task.FromResult(nombresDeActividad);
            
        }
    }
}
