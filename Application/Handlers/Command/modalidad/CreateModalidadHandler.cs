using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class CreateModalidadHandler : IRequestHandler<CreateModalidad, Guid>
    {
        private readonly IModalidad _modalidadrepository;

        public CreateModalidadHandler(IModalidad modalidadrepository)
        {
            _modalidadrepository = modalidadrepository;
        }
        public class ValidaModalidad : AbstractValidator<CreateModalidad>
        {
            public ValidaModalidad()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre de la modalidad, no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateModalidad request, CancellationToken cancellationToken)
        {

            var modalidad = new ModalidadDTO
            {
                Nombre = request.Nombre
            };

            var resultado = await _modalidadrepository.RegisterModalidad(modalidad, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de las modalidades, verifique que los datos enviados sean validos" });
        }
    }
}
