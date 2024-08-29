using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetEstudianteIdHandler : IRequestHandler<GetEstudianteId, EstudiantePersonaUserResponseDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GetEstudianteIdHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;

        }

        public async Task<EstudiantePersonaUserResponseDTO> Handle(GetEstudianteId request, CancellationToken cancellationToken)
        {         
            var estudiante = (Estudiante)_httpContextAccessor.HttpContext.Items["Estudiante"];            

            estudiante = await _context.Estudiante
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.IdDepartamentoNavigation)
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.IdProvinciaNavigation)
                .Include(e => e.IdTipoAdmisionNavigation)
                //.Include(e => e.IdOrganizacionSocialNavigation)
                .FirstOrDefaultAsync(e => e.IdEstudiante == request.IdEstudiante, cancellationToken);

            var personaResponse = _mapper.Map<PersonaDTO>(estudiante.IdPersonaNavigation);
            var estudianteResponse = _mapper.Map<EstudianteDTO>(estudiante);

            var usuario = await _userManager.FindByIdAsync(personaResponse.Usuarioid);
            var usuarioResponse = new UsuarioDto
            {
                Id = usuario.Id,
                Username = usuario.UserName
            };

            var tipoAdmision = _mapper.Map<TipoAdmisionDTO>(estudiante.IdTipoAdmisionNavigation);
            /*var organizacionSocial = estudiante.IdOrganizacionSocialNavigation != null
                ? _mapper.Map<OrganizacionSocialDTO>(estudiante.IdOrganizacionSocialNavigation)
                : null;*/

            var departamento = _mapper.Map<DepartamentoDTO>(estudiante.IdPersonaNavigation.IdDepartamentoNavigation);
            var provincia = estudiante.IdPersonaNavigation.IdProvinciaNavigation != null
                ? _mapper.Map<ProvinciaDTO>(estudiante.IdPersonaNavigation.IdProvinciaNavigation)
                : null;

            var estudianteEncontrado = new EstudiantePersonaUserResponseDTO
            {
                Usuario = usuarioResponse,
                Persona = personaResponse,
                Estudiante = estudianteResponse,
                TipoAdmision = tipoAdmision,
                //OrganizacionSocial = organizacionSocial,
                Departamento = departamento,
                Provincia = provincia
            };
            return estudianteEncontrado;

        }
    }
}
