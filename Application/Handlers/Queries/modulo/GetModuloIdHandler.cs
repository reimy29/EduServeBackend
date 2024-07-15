using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Idioma;
using EduServer_Plataform.Application.Services.Queries.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.modulo
{
    public class GetModuloIdHandler : IRequestHandler<GetModuloId, ModuloDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetModuloIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ModuloDTO> Handle(GetModuloId request, CancellationToken cancellationToken)
        {
            var modulo = (Modulo)_httpContextAccessor.HttpContext.Items["Modulo"];
            var moduloEncontrado = _mapper.Map<ModuloDTO>(modulo);
            return moduloEncontrado;
        }

    }
}
