using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.OrganizacionSocial;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class CreateOrganizacionSocialHandler : IRequestHandler<CreateOrganizacionSocial, Guid>
    {
        private readonly IOrganizacionSocial _organizaciosocialrepository;

        public CreateOrganizacionSocialHandler(IOrganizacionSocial organizacionsocialrepository)
        {
            _organizaciosocialrepository = organizacionsocialrepository;
        }
        public class ValidaOrganizacionSocial : AbstractValidator<CreateOrganizacionSocial>
        {
            public ValidaOrganizacionSocial()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateOrganizacionSocial request, CancellationToken cancellationToken)
        {

            var organizacionsocial = new OrganizacionSocialDTO
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion
            };

            var resultado = await _organizaciosocialrepository.RegisterOrganizacionSocial(organizacionsocial, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de las organizaciones sociales, verifique que los datos enviados sean validos" });
        }
    }
}
