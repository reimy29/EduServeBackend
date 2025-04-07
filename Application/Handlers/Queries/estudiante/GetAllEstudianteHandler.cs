using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Application.Handlers.Queries.estudiante
{
    public class GetAllEstudianteHandler : IRequestHandler<GetAllEstudiantes, List<EstudiantePersonaUserResponseDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;
        public GetAllEstudianteHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;

        }

        public async Task<List<EstudiantePersonaUserResponseDTO>> Handle(GetAllEstudiantes request, CancellationToken cancellationToken)
        {
            var estudiantes = await _context.Estudiante
               .Include(e => e.IdPersonaNavigation)
                   .ThenInclude(p => p.IdDepartamentoNavigation)
               .Include(e => e.IdPersonaNavigation)
                   .ThenInclude(p => p.IdProvinciaNavigation)
               .Include(e => e.IdTipoAdmisionNavigation)
               .Where(e => e.Habilitado == true)
               .OrderByDescending(e => e.CreadoEn)
               .ToListAsync(cancellationToken);

            var listaEstudiantes = new List<EstudiantePersonaUserResponseDTO>();

            foreach (var estudiante in estudiantes)
            {
                var personaResponse = _mapper.Map<PersonaDTO>(estudiante.IdPersonaNavigation);
                var estudianteResponse = _mapper.Map<EstudianteDTO>(estudiante);

                UsuarioDto usuarioResponse = null;
                if (!string.IsNullOrEmpty(personaResponse.Usuarioid))
                {
                    var usuario = await _userManager.FindByIdAsync(personaResponse.Usuarioid);
                    if (usuario != null)
                    {
                        usuarioResponse = new UsuarioDto
                        {
                            Id = usuario.Id,
                            Username = usuario.UserName
                        };
                    }
                }

                var tipoAdmision = _mapper.Map<TipoAdmisionDTO>(estudiante.IdTipoAdmisionNavigation);
                var departamento = _mapper.Map<DepartamentoDTO>(estudiante.IdPersonaNavigation.IdDepartamentoNavigation);
                var provincia = estudiante.IdPersonaNavigation.IdProvinciaNavigation != null
                    ? _mapper.Map<ProvinciaDTO>(estudiante.IdPersonaNavigation.IdProvinciaNavigation)
                    : null;

                var estudianteCompletoResponse = new EstudiantePersonaUserResponseDTO
                {
                    Usuario = usuarioResponse,
                    Persona = personaResponse,
                    Estudiante = estudianteResponse,
                    TipoAdmision = tipoAdmision,
                    Departamento = departamento,
                    Provincia = provincia
                };

                listaEstudiantes.Add(estudianteCompletoResponse);
            }

            return listaEstudiantes;
        }    
    }
}
