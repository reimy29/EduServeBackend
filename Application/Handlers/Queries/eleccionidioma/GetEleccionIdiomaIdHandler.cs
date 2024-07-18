using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.eleccionidioma
{
    public class GetEleccionIdiomaIdHandler : IRequestHandler<GetEleccionIdiomaId, EleccionIdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetEleccionIdiomaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<EleccionIdiomaDTO> Handle(GetEleccionIdiomaId request, CancellationToken cancellationToken)
        {
            var eleccionidioma = (EleccionIdioma)_httpContextAccessor.HttpContext.Items["EleccionIdioma"];
            var eleccionidiomaEncontrado = _mapper.Map<EleccionIdiomaDTO>(eleccionidioma);
            return eleccionidiomaEncontrado;
        }
    }
}
