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
                    join per in _context.Persona on doc.IdPersona equals per.IdPersona into gj
                    from subpet in gj.DefaultIfEmpty()
                    where subpet.NombreCompleto.Contains(request.nombreCompleto)
                    select new
                    {
                        codDocente = doc.CodDocente,
                        Nombre = subpet.NombreCompleto ?? string.Empty,
                        subpet.Ci,
                        subpet.FechaNacimiento,
                        subpet.Sexo,
                        subpet.AnioAdmision,
                        subpet.Celular
                    };



            var result = await query.Cast<object>().ToListAsync();
            return result;
        }
    }
}
