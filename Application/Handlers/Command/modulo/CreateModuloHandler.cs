using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class CreateModuloHandler : IRequestHandler<CreateModulo, Guid>
    {
        private readonly IModulo _modulorepository;

        public CreateModuloHandler(IModulo modulorepository)
        {
            _modulorepository = modulorepository;
        }
        public class ValidaModulo : AbstractValidator<CreateModulo>
        {
            public ValidaModulo()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("Ingrese el nombre no se puede envia un campo vacio");
                RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("Ingrese la fecha de inicio no se puede enviar un campo vacio");
                RuleFor(x => x.FechaFin).NotEmpty().WithMessage("Ingrese la fecha de fin no se puede enviar un campo vacio");
                RuleFor(x => x.IdIdioma).NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacio");
                RuleFor(x => x.IdNivel).NotEmpty().WithMessage("Ingrese el nivel, no se puede enviar un campo vacio");
            }
        }
        public async Task<Guid> Handle(CreateModulo request, CancellationToken cancellationToken)
        {

            var modulo = new ModuloDTO
            {
                Nombre = request.Nombre,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                Estado = request.Estado,
                IdIdioma = request.IdIdioma,
                IdNivel = request.IdNivel
            };

            var resultado = await _modulorepository.RegisterModulo(modulo, cancellationToken);

            if (resultado != Guid.Empty)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del modulo, verifique que los datos enviados sean validos" });
        }

<<<<<<< HEAD
        public async Task<int> Handle(CreateModulo request, CancellationToken cancellationToken)
        {
            var contadorRegistro = 0;

            for (int mes = 1; mes <= 12; mes++)
            {
                int sem = (mes <= 6) ? 1 : 2;
                Guid IdMod = Guid.NewGuid();
                var ModuloDTO = new ModuloDTO
                {
                    IdModulo = IdMod,                   
                };

                var datos = _mapper.Map<Modulo>(ModuloDTO);

                _context.Modulo.Add(datos);

                var resultado = await _context.SaveChangesAsync();

                if (resultado > 0)
                {
                    contadorRegistro += resultado ;
                }
                else
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Oops, algo salió mal. vuelve a intentarlo." });
                }
            }

            if (contadorRegistro == 12)
            {
                return contadorRegistro;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Oops, algo salió mal. vuelve a intentarlo." });
        }
=======
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
