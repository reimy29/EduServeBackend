using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class CreateIdiomaHandler : IRequestHandler<CreateIdioma, Guid>
    {
        private readonly IIdioma _idiomarepository;

        public CreateIdiomaHandler(IIdioma idiomarepository)
        {
            _idiomarepository = idiomarepository;
        }
        public class ValidaIdioma : AbstractValidator<CreateIdioma>
        {
            public ValidaIdioma()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                
            }
        }
        public async Task<Guid> Handle(CreateIdioma request, CancellationToken cancellationToken)
        {

            var idioma = new IdiomaDTO
            {
                Nombre = request.Nombre
                
            };

            var resultado = await _idiomarepository.RegisterIdioma(idioma, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del idioma, verifique que los datos enviados sean validos" });
        }
    }
}
