using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.Docente
{
    public class GetDocenteHandler : IRequestHandler<GetDocentebyName, List<DocenteDTO>>
    {
        private readonly eduserverContext _context;
        //private readonly IMapper _mapper;

        public GetDocenteHandler(eduserverContext context)
        {
            _context = context;
            //_mapper = mapper;
        }


        public async Task<List<DocenteDTO>> Handle(GetDocentebyName request, CancellationToken cancellationToken)
        {
            var query =
                    from doc in _context.Docente
                    join per in _context.Persona on doc.IdPersona equals per.IdPersona 
                    where per.NombreCompleto.Contains(request.NombreCompleto)
                    select new DocenteDTO
                    {
                        IdPersona = doc.IdPersona,
                        Cv = doc.Cv
                                           
                    };

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }
    }
}
