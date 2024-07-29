using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docente
{
    public class UpdateDocenteHandler : IRequestHandler<UpdateDocente, DocenteDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;
        public UpdateDocenteHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaDocente : AbstractValidator<UpdateDocente>
        {
           /* public ValidaDocente()
            {              
                RuleFor(x => x.Cv).NotEmpty().WithMessage("El campo curriculum no puede estar vacio");
               // RuleFor(x => x.IdDocente).NotEmpty().WithMessage("El campo codigo no puede estar vacio");

            }*/
        }

        public async Task<DocenteDTO> Handle(UpdateDocente request, CancellationToken cancellationToken)
        {
            var docente = (Docente)_httpContextAccessor.HttpContext.Items["Docente"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            docente.Cv = request.Cv ?? docente.Cv;
            docente.ActualizadoEn = DateTime.Now;
            docente.ActualizadoPor = userNameSesion;
            await _context.SaveChangesAsync(cancellationToken);
            var estudianteActualizado = _mapper.Map<DocenteDTO>(docente);
            if (estudianteActualizado == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se ha actualizado los datos del docente" });
            }
            return estudianteActualizado;
            
        }
    }
}
