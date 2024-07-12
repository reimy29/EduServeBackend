using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class CreateModuloHandler : IRequestHandler<CreateModulo, Guid>
    {
        private readonly IModulo _modulorepository;

        public CreateModuloHandler(IModulo modulorepository)
        {
            _modulorepository = modulorepository;
        }
        public class ValidaModulo : AbstractValidator<CreateModulo>
        {
            public ValidaModulo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio no se puede enviar un campo vacio");
                RuleFor(x => x.FechaFin).NotEmpty().WithMessage("Ingrese la fecha de fin no se puede enviar un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacio");
                RuleFor(x => x.IdNivel).NotEmpty().WithMessage("Ingrese el nivel, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateModulo request, CancellationToken cancellationToken)
        {

            var modulo = new ModuloDTO
            {
                Nombre = request.Nombre,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                Estado = request.Estado,
                IdIdioma = request.IdIdioma,
                IdNivel = request.IdNivel
            };

            var resultado = await _modulorepository.RegisterModulo(modulo, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del modulo, verifique que los datos enviados sean validos" });
        }

    }
}
