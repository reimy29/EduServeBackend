using EduServer_Plataform.Application.Services.Command.EleccionIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.EleccionIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.eleccionidioma
{
    public class CreateEleccionIdiomaHandler : IRequestHandler<CreateEleccionIdioma, Guid>
    {
        private readonly IEleccionIdioma _eleccionidiomarepository;

        public CreateEleccionIdiomaHandler(IEleccionIdioma eleccionidiomarepository)
        {
            _eleccionidiomarepository = eleccionidiomarepository;
        }
        public class ValidaEleccionIdioma : AbstractValidator<CreateEleccionIdioma>
        {
            public ValidaEleccionIdioma()
            {
                RuleFor(x => x.IdInscripcion).NotEmpty().WithMessage("Ingrese el nombre del estudiante no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma no se puede enviar un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateEleccionIdioma request, CancellationToken cancellationToken)
        {

            var eleccionidioma = new EleccionIdiomaDTO
            {
                IdInscripcion = request.IdInscripcion,
                IdIdioma = request.IdIdioma,
                IdModulo = request.IdModulo
            };

            var resultado = await _eleccionidiomarepository.RegisterEleccionIdioma(eleccionidioma, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la eleccion idioma, verifique que los datos enviados sean validos" });
        }

    }
}
