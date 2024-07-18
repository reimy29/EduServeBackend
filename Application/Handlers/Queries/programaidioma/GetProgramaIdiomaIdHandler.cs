using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programaidioma
{
    public class GetProgramaIdiomaIdHandler : IRequestHandler<GetProgramaIdiomaId, ProgramaIdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetProgramaIdiomaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ProgramaIdiomaDTO> Handle(GetProgramaIdiomaId request, CancellationToken cancellationToken)
        {
            var programaidioma = (ProgramaIdioma)_httpContextAccessor.HttpContext.Items["ProgramaIdioma"];
            var programaidiomaEncontrado = _mapper.Map<ProgramaIdiomaDTO>(programaidioma);
            return programaidiomaEncontrado;
        }
    }
}
