using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class CreateUnidadHandler : IRequestHandler<CreateUnidad, Guid>
    {
        private readonly IUnidad _unidadrepository;

        public CreateUnidadHandler(IUnidad unidadrepository)
        {
            _unidadrepository = unidadrepository;
        }
        public class ValidaUnidad : AbstractValidator<CreateUnidad>
        {
            public ValidaUnidad()
            {
                RuleFor(x => x.NroUnidad).NotEmpty().WithMessage("Ingrese el numero de unidad, no se puede envia un campo vacio");
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre, no se puede envia un campo vacio");
                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateUnidad request, CancellationToken cancellationToken)
        {

            var unidad = new UnidadDTO
            {
                NroUnidad = request.NroUnidad,
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Documento = request.Documento,
                IdModulo = request.IdModulo
            };

            var resultado = await _unidadrepository.RegisterUnidad(unidad, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la unidad, verifique que los datos enviados sean validos" });
        }
    }
}
