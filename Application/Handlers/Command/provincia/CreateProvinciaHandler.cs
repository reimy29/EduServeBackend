using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class CreateProvinciaHandler : IRequestHandler<CreateProvincia, Guid>
    {
        private readonly IProvincia _provinciarepository;

        public CreateProvinciaHandler(IProvincia provinciarepository) 
        {
            _provinciarepository = provinciarepository;
        }

        public class ValidaProvincia : AbstractValidator<CreateProvincia> 
        {
            public ValidaProvincia() 
            {
                RuleFor(x => x.NombreProvincia).NotEmpty();
            }
        }

        public async Task<Guid> Handle(CreateProvincia request, CancellationToken cancellationToken)
        {
            var provincia = new ProvinciaDTO
            {
                NombreProvincia = request.NombreProvincia,
                IdDepartamento = request.IdDepartamento
            };

            var resultado = await _provinciarepository.RegisterProvincia(provincia, cancellationToken);

            if (resultado != Guid.Empty) 
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la provincia, verifique que los datos enviados sean validos" });
        }
    }
}
