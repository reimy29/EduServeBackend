using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class CreateRegistroHandler : IRequestHandler<CreateRegistro, Guid>
    {
        private readonly IRegistro _registrorepository;

        public CreateRegistroHandler(IRegistro registrorepository)
        {
            _registrorepository = registrorepository;
        }
        public class ValidaRegistro : AbstractValidator<CreateRegistro>
        {
            public ValidaRegistro()
            {
<<<<<<< HEAD
                IdRegistro = IdReg,
                FechaRegistro = DateTime.Now,
                Estado =  request.Estado,
                TotalPrecio = request.TotalPrecio,
                IdGrupo = request.IdGrupo,
                IdEstudiante = request.IdEstudiante,
                NotaFinal= request.NotaFinal

=======
                RuleFor(x => x.FechaRegistro).NotEmpty().WithMessage("Ingrese la fecha de registro, no se puede envia un campo vacio");
                RuleFor(x => x.Estado).NotEmpty().WithMessage("Ingrese el estado, no se puede enviar un campo vacio");
                RuleFor(x => x.NotaFinal).NotEmpty().WithMessage("Ingrese la nota final, no se puede enviar un campo vacio");
                RuleFor(x => x.TotalPrecio).NotEmpty().WithMessage("Ingrese el total de precio, no se puede envia un campo vacio");
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Ingrese el grupo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("Ingrese el estudiante, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateRegistro request, CancellationToken cancellationToken)
        {

            var registro = new RegistroDTO
            {
                FechaRegistro = request.FechaRegistro,
                Estado = request.Estado,
                NotaFinal = request.NotaFinal,
                TotalPrecio = request.TotalPrecio,
                IdGrupo = request.IdGrupo,
                IdPersona = request.IdPersona
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            };

            var resultado = await _registrorepository.RegisterRegistro(registro, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de los registros, verifique que los datos enviados sean validos" });
        }
    }
}
