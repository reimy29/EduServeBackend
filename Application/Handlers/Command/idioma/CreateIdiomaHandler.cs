using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class CreateIdiomaHandler : IRequestHandler<CreateIdioma, IdiomaDTO>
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
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede enviar un campo vacío");
                RuleFor(x => x.Sigla).NotEmpty().WithMessage("Ingrese la sigla no se puede enviar un campo vacío");

            }
        }
        public async Task<IdiomaDTO> Handle(CreateIdioma request, CancellationToken cancellationToken)
        {      

            var idioma = new IdiomaDTO
            {
                Nombre = request.Nombre,
                Sigla = request.Sigla
                
            };

            var resultado = await _idiomarepository.RegisterIdioma(idioma, cancellationToken);

            /*if (resultado.IdIdioma != Guid.Empty)
            {*/
                return resultado;
            //}
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del idioma, verifique que los datos enviados sean validos" });
        }
    }
}
