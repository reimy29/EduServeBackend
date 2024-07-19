using AutoMapper;
using EduServer_Plataform.Application.Services.Queries.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EduServer_Plataform.Application.Handlers.Queries.grupo
{
    public class GetAllGrupoHandler : IRequestHandler<GetAllGrupo, List<GrupoDocenteResponseDTO>>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<UserValidate> _userManager;
        public GetAllGrupoHandler(eduserverContext context, IMapper mapper, UserManager<UserValidate> userManager)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;

        }

        public async Task<List<GrupoDocenteResponseDTO>> Handle(GetAllGrupo request, CancellationToken cancellationToken)
        {
            var grupos = await _context.Grupo
                .Include(g => g.IdDocenteNavigation)
                    .ThenInclude(d => d.IdPersonaNavigation)
                .Include(g => g.IdTurnoNavigation)
                .Include(g => g.IdModuloNavigation)
                .Include(g => g.IdModalidadNavigation)
                .Where(g => g.Habilitado == true)
                .ToListAsync(cancellationToken);

            var listaGrupos = new List<GrupoDocenteResponseDTO>();

            foreach (var grupo in grupos)
            {
                var docente = grupo.IdDocenteNavigation;
                var personaDocente = docente.IdPersonaNavigation;

                var docenteDto = _mapper.Map<DocenteDTO>(docente);
                var personaDocenteDto = _mapper.Map<PersonaDTO>(personaDocente);

                var grupoResponse = new GrupoDocenteResponseDTO
                {
                    // Mapear otras propiedades del grupo...
                    Docente = new DocenteDTO
                    {
                        IdDocente = docenteDto.IdDocente,
                        IdPersona = personaDocenteDto.IdPersona,
                        Cv = docenteDto.Cv,
                        //Persona = personaDocenteDto // Asignar la información de la persona al docente
                    },
                    Modulo = _mapper.Map<ModuloDTO>(grupo.IdModuloNavigation),
                    Modalidad = _mapper.Map<ModalidadDTO>(grupo.IdModalidadNavigation),
                    Turno = _mapper.Map<TurnoDTO>(grupo.IdTurnoNavigation)
                };

                listaGrupos.Add(grupoResponse);
            }

            return listaGrupos;
        }
    }
}
