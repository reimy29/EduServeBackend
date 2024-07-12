using EduServer_Plataform.Application.Services.Command.Dia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Dia;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.dia
{
    public class CreateDiaHandler : IRequestHandler<CreateDia, Guid>
    {
        private readonly IDia _diarepository;

        public CreateDiaHandler(IDia diarepository)
        {
            _diarepository = diarepository;
        }
        public class ValidaDia : AbstractValidator<CreateDia>
        {
            public ValidaDia()
            {
                RuleFor(x => x.NombreDia).NotEmpty().WithMessage("Ingrese el dia, no se puede envia un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateDia request, CancellationToken cancellationToken)
        {

            var dia = new DiaDTO
            {
                NombreDia = request.NombreDia
            };

            var resultado = await _diarepository.RegisterDia(dia, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los dias, verifique que los datos enviados sean validos" });
        }
    }
}
