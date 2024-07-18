using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Queries.persona
{
    public class GetPersonaIdHandler : IRequestHandler<GetPersonaId, PersonaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPersonaIdHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<PersonaDTO> Handle(GetPersonaId request, CancellationToken cancellationToken)
        {
            var persona = (Persona)_httpContextAccessor.HttpContext.Items["Persona"];
            var personaEncontrada = _mapper.Map<PersonaDTO>(persona);
            return personaEncontrada;
        }
    }
}
