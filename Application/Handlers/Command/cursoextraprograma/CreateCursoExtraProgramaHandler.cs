using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class CreateCursoExtraProgramaHandler : IRequestHandler<CreateCursoExtraPrograma, Guid>
    {
        private readonly ICursoExtraPrograma _cursoextraprogramarepository;

        public CreateCursoExtraProgramaHandler(ICursoExtraPrograma cursoextraprogramarepository)
        {
            _cursoextraprogramarepository = cursoextraprogramarepository;
        }
        public class ValidaCursoExtraPrograma : AbstractValidator<CreateCursoExtraPrograma>
        {
            public ValidaCursoExtraPrograma()
            {
                RuleFor(x => x.IdCursoExtra).NotEmpty().WithMessage("Ingrese el nombre de curso, no se puede envia un campo vacio");
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("Ingrese el programa, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateCursoExtraPrograma request, CancellationToken cancellationToken)
        {

            var cursoextraprograma = new CursoExtraProgramaDTO
            {
                IdCursoExtra = request.IdCursoExtra,
                IdPrograma = request.IdPrograma
            };

            var resultado = await _cursoextraprogramarepository.RegisterCursoExtraPrograma(cursoextraprograma, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los curso extras programas, verifique que los datos enviados sean validos" });
        }
    }
}
