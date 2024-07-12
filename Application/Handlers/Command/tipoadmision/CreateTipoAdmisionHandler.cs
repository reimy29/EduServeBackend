using EduServer_Plataform.Application.Services.Command.TipoAdmision;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.TipoAdmision;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.tipoadmision
{
    public class CreateTipoAdmisionHandler : IRequestHandler<CreateTipoAdmision, Guid>
    {
        private readonly ITipoAdmision _tipoadmisionrepository;

        public CreateTipoAdmisionHandler(ITipoAdmision tipoadmisionrepository)
        {
            _tipoadmisionrepository = tipoadmisionrepository;
        }

        public class ValidaTipoAdmision : AbstractValidator<CreateTipoAdmision>
        {
            public ValidaTipoAdmision()
            {
                RuleFor(x => x.Nombre).NotEmpty();
            }
        }

        public async Task<Guid> Handle(CreateTipoAdmision request, CancellationToken cancellationToken)
        {
            var tipoadmision = new TipoAdmisionDTO
            {
                Nombre = request.Nombre
            };

            var resultado = await _tipoadmisionrepository.RegisterTipoAdmision(tipoadmision, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del tipo de admision, verifique que los datos enviados sean validos" });
        }



    }
}
