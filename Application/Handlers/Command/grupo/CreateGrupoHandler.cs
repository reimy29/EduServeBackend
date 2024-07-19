using EduServer_Plataform.Application.Services.Command.Grupo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Grupo;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupo
{
    public class CreateGrupoHandler : IRequestHandler<CreateGrupo, GrupoDTO>
    {
        private readonly IGrupo _gruporepository;

        public CreateGrupoHandler(IGrupo gruporepository)
        {
            _gruporepository = gruporepository;
        }
        public class ValidaGrupo : AbstractValidator<CreateGrupo>
        {
            public ValidaGrupo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                RuleFor(x => x.Cupos).NotEmpty().WithMessage("Ingrese los cupos, no se puede enviar un campo vacio");
                RuleFor(x => x.CuentaZoom).NotEmpty().WithMessage("Ingrese una cuenta de zoom, no se puede enviar un campo vacio");
                RuleFor(x => x.ContrasenaZoom).NotEmpty().WithMessage("Ingrese la contraseña, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdDocente).NotEmpty().WithMessage("Ingrese el docente, no se puede enviar un campo vacio");
                RuleFor(x => x.IdModalidad).NotEmpty().WithMessage("Ingrese la modalidad, no se puede enviar un campo vacio");
            }
        }
        public async Task<GrupoDTO> Handle(CreateGrupo request, CancellationToken cancellationToken)
        {

            var grupo = new GrupoDTO
            {
                Nombre = request.Nombre,
                Cupos = request.Cupos,
                CuentaZoom = request.CuentaZoom,
                ContrasenaZoom = request.ContrasenaZoom,
                NombreAuxiliar = request.NombreAuxiliar,
                CelularAuxiliar = request.CelularAuxiliar,
                IdTurno = request.IdTurno,
                IdModulo = request.IdModulo,
                IdDocente = request.IdDocente,
                IdModalidad = request.IdModalidad
            };

            var nuevoGrupo = await _gruporepository.RegisterGrupo(grupo, cancellationToken);

            if (nuevoGrupo == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del los grupos, verifique que los datos enviados sean validos" });
            }
            return nuevoGrupo;
        }
    }
}
