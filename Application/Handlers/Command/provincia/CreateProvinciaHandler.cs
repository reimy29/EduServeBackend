using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Provincia;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class CreateProvinciaHandler : IRequestHandler<CreateProvincia, ProvinciaDTO>
    {
        private readonly IProvincia _provinciarepository;
        private readonly eduserverContext _context;

        public CreateProvinciaHandler(IProvincia provinciarepository, eduserverContext context) 
        {
            _provinciarepository = provinciarepository;
            _context = context;
        }

        public class ValidaProvincia : AbstractValidator<CreateProvincia> 
        {
            public ValidaProvincia() 
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.IdDepartamento)
                    .NotEmpty().WithMessage("Ingrese el departamento, no se puede enviar un campo vacío");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Provincia
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        public async Task<ProvinciaDTO> Handle(CreateProvincia request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de provincia ya existe" });
            }

            var provinciaData = new ProvinciaDTO
            {
                Nombre = request.Nombre.Trim(),
                IdDepartamento = request.IdDepartamento
            };

            var nuevoProvincia = await _provinciarepository.RegisterProvincia(provinciaData, cancellationToken);

            if (nuevoProvincia == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la provincia, verifique que los datos enviados sean validos" });
            }
            return nuevoProvincia;
        }
    }
}
