using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Nivel;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class CreateNivelHandler : IRequestHandler<CreateNivel, Guid>
    {
        private readonly INivel _nivelrepository;

        public CreateNivelHandler(INivel nivelrepositorty)
        {
            _nivelrepository = nivelrepositorty;
        }
        public class ValidaNivel : AbstractValidator<CreateNivel>
        {
            public ValidaNivel()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateNivel request, CancellationToken cancellationToken)
        {

            var nivel = new NivelDTO
            {
                Nombre = request.Nombre
            };

            var resultado = await _nivelrepository.RegisterNivel(nivel, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del nivel, verifique que los datos enviados sean validos" });
        }

    }
}
