using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.persona
{
    public class GetAllPersonaHandler : IRequestHandler<GetAllPersona, List<PersonaDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public GetAllPersonaHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PersonaDTO>> Handle(GetAllPersona request, CancellationToken cancellationToken)
        {
            var getPersona = await _context.Persona
                                .Where(i => i.Habilitado == true)
                                .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
                                .ToListAsync(cancellationToken);
            var personas = _mapper.Map<List<PersonaDTO>>(getPersona);
            return personas;
        }
    }
}
