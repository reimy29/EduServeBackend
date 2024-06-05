using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetEstudianteHandler : IRequestHandler<GetEstudianteByName, List<object>>
    {

        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetEstudianteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<object>> Handle(GetEstudianteByName request, CancellationToken cancellationToken)
        {
            //consulta equivalente con outer join
            var query =
                    from est in _context.Estudiante
                    join per in _context.Persona on est.IdPersona equals per.IdPersona into gj
                    from subpet in gj.DefaultIfEmpty()
                    where subpet.NombreCompleto.Contains(request.nombreCompleto)
                    select new
                    {
                        codEst = est.CodEstudiante,
                        Nombre = subpet.NombreCompleto ?? string.Empty,
                        subpet.Ci,
                        subpet.Sexo,
                        subpet.AnioAdmision,
                        subpet.Celular
                    };



            var result = await query.Cast<object>().ToListAsync();
            return result;
        }
    }
}
