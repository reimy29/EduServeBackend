using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modalidad
{
    public class GetAllModalidadHandler : IRequestHandler<GetAllModalidad, List<ModalidadDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllModalidadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ModalidadDTO>> Handle(GetAllModalidad request, CancellationToken cancellationToken)
        {
            var getmodalidades = await _context.Modalidad
                                .Where(i => i.Habilitado == true)
                                .ToListAsync(cancellationToken);
            var modalidades = _mapper.Map<List<ModalidadDTO>>(getmodalidades);
            return modalidades;
        }
    }
}
