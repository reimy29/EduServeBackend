using EduServer_Plataform.Application.Services.Command.CursoExtra;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtra;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextra
{
    public class CreateCursoExtraHandler : IRequestHandler<CreateCursoExtra, Guid>
    {
        private readonly ICursoExtra _cursoextrarepository;

        public CreateCursoExtraHandler(ICursoExtra cursoextrarepository)
        {
            _cursoextrarepository = cursoextrarepository;
        }
        public class ValidaCursoExtra : AbstractValidator<CreateCursoExtra>
        {
            public ValidaCursoExtra()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio no se puede enviar un campo vacio");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Ingrese la fecha de fin no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateCursoExtra request, CancellationToken cancellationToken)
        {

            var cursoextra = new CursoExtraDTO
            {
                Nombre = request.Nombre,
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin
            };

            var resultado = await _cursoextrarepository.RegisterCursoExtra(cursoextra, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los curso extras, verifique que los datos enviados sean validos" });
        }

    }
}
