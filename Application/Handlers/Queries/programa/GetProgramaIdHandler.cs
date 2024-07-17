using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.programa
{
    public class GetProgramaIdHandler : IRequestHandler<GetProgramaId, ProgramaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetProgramaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ProgramaDTO> Handle(GetProgramaId request, CancellationToken cancellationToken)
        {
            var programa = (Programa)_httpContextAccessor.HttpContext.Items["Programa"];
            var programaEncontrado = _mapper.Map<ProgramaDTO>(programa);
            return programaEncontrado;
        }
    }
}
