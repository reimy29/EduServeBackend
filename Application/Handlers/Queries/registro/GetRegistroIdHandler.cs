using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.registro
{
    public class GetRegistroIdHandler : IRequestHandler<GetRegistroId, RegistroDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetRegistroIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<RegistroDTO> Handle(GetRegistroId request, CancellationToken cancellationToken)
        {
            var idioma = (Registro)_httpContextAccessor.HttpContext.Items["Registro"];
            var registroEncontrado = _mapper.Map<RegistroDTO>(idioma);
            return registroEncontrado;
        }
    }
}
