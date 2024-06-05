using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.Docente
{
    public class GetDocenteHandler : IRequestHandler<GetDocentebyName, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetDocenteHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<List<object>> Handle(GetDocentebyName request, CancellationToken cancellationToken)
        {
            var query =
                    from doc in _context.Docente
                    join per in _context.Persona on doc.IdPersona equals per.IdPersona 
                    where per.NombreCompleto.Contains(request.nombreCompleto)
                    select new
                    {
                        codDocente = doc.CodDocente,
                        Nombre = per.NombreCompleto ?? string.Empty,
                        per.Ci,
                        per.FechaNacimiento,
                        per.Sexo,
                        per.AnioAdmision,
                        per.Celular
                    };



            var result = await query.Cast<object>().ToListAsync(cancellationToken: cancellationToken);
            return result;
        }
    }
}
