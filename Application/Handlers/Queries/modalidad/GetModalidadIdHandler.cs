using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modalidad
{
    public class GetModalidadIdHandler : IRequestHandler<GetModalidadId, ModalidadDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetModalidadIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ModalidadDTO> Handle(GetModalidadId request, CancellationToken cancellationToken)
        {
            var modalidad = (Modalidad)_httpContextAccessor.HttpContext.Items["Modalidad"];
            var modalidadEncontrado = _mapper.Map<ModalidadDTO>(modalidad);
            return modalidadEncontrado;
        }
    }
}
