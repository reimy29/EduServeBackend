using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using AutoMapper;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.docente
{
    public class GetDocenteIdHandler : IRequestHandler<GetDocenteId, DocentePersonaUserResponseDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GetDocenteIdHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<DocentePersonaUserResponseDTO> Handle(GetDocenteId request, CancellationToken cancellationToken)
        {
            var docente = (Docente)_httpContextAccessor.HttpContext.Items["Docente"];
            docente = await _context.Docente
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.IdDepartamentoNavigation)
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.IdProvinciaNavigation)                
                .FirstOrDefaultAsync(e => e.IdDocente == request.IdDocente, cancellationToken);

            var personaResponse = _mapper.Map<PersonaDTO>(docente.IdPersonaNavigation);
            var docenteResponse = _mapper.Map<DocenteDTO>(docente);

            var usuario = await _userManager.FindByIdAsync(personaResponse.Usuarioid);
            var usuarioResponse = new UsuarioDto
            {
                Id = usuario.Id,
                Username = usuario.UserName
            };
         

            var departamento = _mapper.Map<DepartamentoDTO>(docente.IdPersonaNavigation.IdDepartamentoNavigation);
            var provincia = docente.IdPersonaNavigation.IdProvinciaNavigation != null
                ? _mapper.Map<ProvinciaDTO>(docente.IdPersonaNavigation.IdProvinciaNavigation)
                : null;

            var estudianteEncontrado = new DocentePersonaUserResponseDTO
            {
                Usuario = usuarioResponse,
                Persona = personaResponse,
                Docente = docenteResponse,              
                Departamento = departamento,
                Provincia = provincia
            };
            return estudianteEncontrado;
        }  
    }
}
