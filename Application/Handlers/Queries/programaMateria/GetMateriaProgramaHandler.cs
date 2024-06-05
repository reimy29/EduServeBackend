using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programaMateria
{
    public class GetMateriaProgramaHandler : IRequestHandler<GetMateriaPrograma, List<object>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetMateriaProgramaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<List<object>> Handle(GetMateriaPrograma request, CancellationToken cancellationToken)
        {
            var materias = _mapper.Map<List<object>>(from programaMateria in _context.ProgramaMateria
                                                     join programa in _context.Programa on programaMateria.IdPrograma equals programa.IdPrograma
                                                     join materia in _context.Materia on programaMateria.IdMateria equals materia.IdMateria
                                                     where programaMateria.IdPrograma == request.IdPrograma
                                                     select new { materia.IdMateria, materia.Nombre });
            return Task.FromResult(materias);
        }
    }
}
