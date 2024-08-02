using EduServer_Plataform.Application.Services.Command.CursoExtraPrograma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.CursoExtraPrograma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.cursoextraprograma
{
    public class CreateCursoExtraProgramaHandler : IRequestHandler<CreateCursoExtraPrograma, CursoExtraProgramaDTO>
    {
        private readonly ICursoExtraPrograma _cursoextraprogramarepository;
        private readonly eduserverContext _context;

        public CreateCursoExtraProgramaHandler(ICursoExtraPrograma cursoextraprogramarepository, eduserverContext context)
        {
            _cursoextraprogramarepository = cursoextraprogramarepository;
            _context = context;
        }
        public class ValidaCursoExtraPrograma : AbstractValidator<CreateCursoExtraPrograma>
        {
            public ValidaCursoExtraPrograma()
            {
                RuleFor(x => x.IdCursoExtra).NotEmpty().WithMessage("Ingrese el nombre de curso, no se puede envia un campo vacio");
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("Ingrese el programa, no se puede enviar un campo vacio");
            }
        }
        public async Task<CursoExtraProgramaDTO> Handle(CreateCursoExtraPrograma request, CancellationToken cancellationToken)
        {

            var cursoextraprogramaData = new CursoExtraProgramaDTO
            {
                IdCursoExtra = request.IdCursoExtra,
                IdPrograma = request.IdPrograma
            };

            var nuevoCursoExtraPrograma = await _cursoextraprogramarepository.RegisterCursoExtraPrograma(cursoextraprogramaData, cancellationToken);

            if (nuevoCursoExtraPrograma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los curso extras programas, verifique que los datos enviados sean validos" });
            }
            return nuevoCursoExtraPrograma;
        }
    }
}
