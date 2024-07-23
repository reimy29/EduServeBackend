using AutoMapper;
using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class UpdateProgramaIdiomaHandler : IRequestHandler<UpdateProgramaIdioma, ProgramaIdiomaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateProgramaIdiomaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaProgramaIdioma : AbstractValidator<UpdateProgramaIdioma>
        {
            public ValidaProgramaIdioma()
            {
                RuleFor(x => x.IdPrograma)
                     .NotEmpty().WithMessage("Ingrese el programa, no se puede enviar un campo vacío");

                RuleFor(x => x.IdIdioma)
                    .NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacío");
            }
        }
        public async Task<ProgramaIdiomaDTO> Handle(UpdateProgramaIdioma request, CancellationToken cancellationToken)
        {
            var programaidioma = (ProgramaIdioma)_httpContextAccessor.HttpContext.Items["ProgramaIdioma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            programaidioma.IdPrograma = request.IdPrograma ?? programaidioma.IdPrograma;
            programaidioma.IdIdioma = request.IdIdioma ?? programaidioma.IdIdioma;
            programaidioma.ActualizadoEn = DateTime.Now;
            programaidioma.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var programaidiomaActualizado = _mapper.Map<ProgramaIdiomaDTO>(programaidioma);
            return programaidiomaActualizado;
        }
    }
}
