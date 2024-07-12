using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Pais;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class CreatePaisHandler : IRequestHandler<CreatePais, Guid>
    {
        private readonly IPais _paisrepository;

        public CreatePaisHandler (IPais paisrepository ) 
        {
            _paisrepository = paisrepository;
        }

        public class ValidaPais : AbstractValidator<CreatePais>
        {
            public ValidaPais()
            {
                RuleFor(x => x.NombrePais).NotEmpty();
            }
        }

        public async Task<Guid> Handle(CreatePais request, CancellationToken cancellationToken)
        {
            var pais = new PaisDTO
            {
                NombrePais = request.NombrePais
            };

            var resultado = await _paisrepository.RegisterPais(pais, cancellationToken);

            if(resultado != Guid.Empty) 
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del Pais, verifique que los datos enviados sean validos"});
        }
    }
}
