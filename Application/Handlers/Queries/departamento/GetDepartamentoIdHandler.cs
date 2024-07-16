using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.departamento
{
    public class GetDepartamentoIdHandler : IRequestHandler<GetDepartamentoId, DepartamentoDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDepartamentoIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<DepartamentoDTO> Handle(GetDepartamentoId request, CancellationToken cancellationToken)
        {
            var departamento = (Departamento)_httpContextAccessor.HttpContext.Items["Departamento"];
            var departamentoEncontrado = _mapper.Map<DepartamentoDTO>(departamento);
            return departamentoEncontrado;
        }
    }
}
