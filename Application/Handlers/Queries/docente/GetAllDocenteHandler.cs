using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Application.Handlers.Queries.docente
{
    public class GetAllDocenteHandler : IRequestHandler<GetAllDocentes, List<DocentePersonaUserResponseDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;
        public GetAllDocenteHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;

        }


        public async Task<List<DocentePersonaUserResponseDTO>> Handle(GetAllDocentes request, CancellationToken cancellationToken)
        {
            var docentes = await _context.Docente
               .Include(e => e.IdPersonaNavigation)
                   .ThenInclude(p => p.IdDepartamentoNavigation)
               .Include(e => e.IdPersonaNavigation)
                   .ThenInclude(p => p.IdProvinciaNavigation)              
               .Where(e => e.Habilitado == true)
               .OrderByDescending(e => e.CreadoEn) ///aqui trae de forma ordenada descendiente
               .ToListAsync(cancellationToken);

            var listaDocentes = new List<DocentePersonaUserResponseDTO>();

            foreach (var docente in docentes)
            {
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

                var estudianteCompletoResponse = new DocentePersonaUserResponseDTO
                {
                    Usuario = usuarioResponse,
                    Persona = personaResponse,
                    Docente = docenteResponse,                   
                    Departamento = departamento,
                    Provincia = provincia
                };

                listaDocentes.Add(estudianteCompletoResponse);
            }

            return listaDocentes;
        }
    }
}
