using EduServer_Plataform.Application.Services.Queries.Materia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.materia
{
    public class GetMateriaHandler: IRequestHandler<GetMateria, List<MateriaDTO>>
    {
        private readonly eduserverContext _context;

        public GetMateriaHandler(eduserverContext context)
        {
            _context = context;            
        }

        public Task<List<MateriaDTO>> Handle(GetMateria request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
