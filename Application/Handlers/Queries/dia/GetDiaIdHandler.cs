using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Dia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.dia
{
    public class GetDiaIdHandler : IRequestHandler<GetDiaId, DiaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetDiaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<DiaDTO> Handle(GetDiaId request, CancellationToken cancellationToken)
        {
            var dia = (Dia)_httpContextAccessor.HttpContext.Items["Dia"];
            var diaEncontrado = _mapper.Map<DiaDTO>(dia);
            return diaEncontrado;
        }
    }
}
