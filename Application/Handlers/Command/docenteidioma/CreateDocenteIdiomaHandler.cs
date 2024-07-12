using EduServer_Plataform.Application.Services.Command.DocenteIdioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.DocenteIdioma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteidioma
{
    public class CreateDocenteIdiomaHandler : IRequestHandler<CreateDocenteIdioma, Guid>
    {
        private readonly IDocenteIdioma _docenteidiomarepository;

        public CreateDocenteIdiomaHandler(IDocenteIdioma docenteidiomarepository)
        {
            _docenteidiomarepository = docenteidiomarepository;
        }
        public class ValidaDocenteIdioma : AbstractValidator<CreateDocenteIdioma>
        {
            public ValidaDocenteIdioma()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("Ingrese el nombre del docente, no se puede envia un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateDocenteIdioma request, CancellationToken cancellationToken)
        {

            var docenteidioma = new DocenteIdiomaDTO
            {
                IdPersona = request.IdPersona,
                IdIdioma = request.IdIdioma
            };

            var resultado = await _docenteidiomarepository.RegisterDocenteIdioma(docenteidioma, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de docente idioma, verifique que los datos enviados sean validos" });
        }
    }
}
