using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Actividad;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.actividad
{
    public class GetActividadMateriaHandler : IRequestHandler<GetActividadMateria, List<object>>
    {

        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetActividadMateriaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public Task<List<object>> Handle(GetActividadMateria request, CancellationToken cancellationToken)
        {
                                                               
            var nombresDeActividad = _mapper.Map<List<object>>(from ra in _context.RegistroActividad 
                                                               join reg in _context.Registro on ra.IdRegistro equals reg.IdRegistro
                                                               join a in _context.Actividad on ra.IdActividad equals a.IdActividad                                                             
                                                               where reg.IdMateria == request.IdMateria
                                                               select new { ra.IdActividad, a.Nombre, a.Descripcion });
            return Task.FromResult(nombresDeActividad);
        }
    }
}
