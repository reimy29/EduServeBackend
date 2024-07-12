using EduServer_Plataform.Application.Services.Command.GrupoTurno;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.GrupoTurno;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.grupoturno
{
    public class CreateGrupoTurnoHandler : IRequestHandler<CreateGrupoTurno, Guid>
    {
        private readonly IGrupoTurno _grupoturnorepository;

        public CreateGrupoTurnoHandler(IGrupoTurno grupoturnorepository)
        {
            _grupoturnorepository = grupoturnorepository;
        }
        public class ValidaGrupoTurno : AbstractValidator<CreateGrupoTurno>
        {
            public ValidaGrupoTurno()
            {
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Ingrese el nombre del grupo, no se puede envia un campo vacio");
                RuleFor(x => x.IdTurno).NotEmpty().WithMessage("Ingrese el turno, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateGrupoTurno request, CancellationToken cancellationToken)
        {

            var grupoturno = new GrupoTurnoDTO
            {
                IdGrupo = request.IdGrupo,
                IdTurno = request.IdTurno
            };

            var resultado = await _grupoturnorepository.RegisterGrupoTurno(grupoturno, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los grupos turnos, verifique que los datos enviados sean validos" });
        }
    }
}
