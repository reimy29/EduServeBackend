using EduServer_Plataform.Application.Services.Command.ProgramaIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.ProgramaIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programaidioma
{
    public class CreateProgramaIdiomaHandler : IRequestHandler<CreateProgramaIdioma, Guid>
    {
        private readonly IProgramaIdioma _programaidiomarepository;

        public CreateProgramaIdiomaHandler(IProgramaIdioma programaidiomarepository)
        {
            _programaidiomarepository = programaidiomarepository;
        }
        public class ValidaProgramaIdioma : AbstractValidator<CreateProgramaIdioma>
        {
            public ValidaProgramaIdioma()
            {
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("Ingrese el nombre del programa, no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateProgramaIdioma request, CancellationToken cancellationToken)
        {

            var programaidioma = new ProgramaIdiomaDTO
            {
                IdPrograma = request.IdPrograma,
                IdIdioma = request.IdIdioma
            };

            var resultado = await _programaidiomarepository.RegisterProgramaIdioma(programaidioma, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los programas e idiomas, verifique que los datos enviados sean validos" });
        }

    }
}
