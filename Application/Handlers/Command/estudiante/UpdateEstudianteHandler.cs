using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class UpdateEstudianteHandler : IRequestHandler<UpdateEstudiante, EstudianteDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateEstudianteHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaEstudiante : AbstractValidator<UpdateEstudiante>
        {
            public ValidaEstudiante()
            {                                
                RuleFor(x => x. IdTipoAdmision).NotEmpty(). WithMessage("El id de tipo de admision no puede estar vacio el campo");
            }
        }

        public async Task<EstudianteDTO> Handle(UpdateEstudiante request, CancellationToken cancellationToken)
        {
            
            var estudiante = (Estudiante)_httpContextAccessor.HttpContext.Items["Estudiante"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            estudiante.OrganizacionSocial = request.OrganizacionSocial ?? estudiante.OrganizacionSocial;
            //estudiante.IdOrganizacionSocial = request.IdOrganizacionSocial ?? estudiante.IdOrganizacionSocial;
            estudiante.IdTipoAdmision = request.IdTipoAdmision ?? estudiante.IdTipoAdmision;
            estudiante.ActualizadoEn = DateTime.Now;
            estudiante.ActualizadoPor = userNameSesion;
            await _context.SaveChangesAsync(cancellationToken);
            var estudianteActualizado = _mapper.Map<EstudianteDTO>(estudiante);
            if (estudianteActualizado == null)
                {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se actualizaron los datos del estudiante, verifique que los datos enviados sean validos" });
                }
            return estudianteActualizado;
           
        }
    }
}
