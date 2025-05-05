using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modulo;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class CreateModuloHandler : IRequestHandler<CreateModulo, ModuloDTO>
    {
        private readonly IModulo _modulorepository;
        private readonly eduserverContext _context;

        public CreateModuloHandler(IModulo modulorepository, eduserverContext context)
        {
            _modulorepository = modulorepository;
            _context = context;
        }
        public class ValidaModulo : AbstractValidator<CreateModulo>
        {
            public ValidaModulo()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(30).WithMessage("El nombre no puede exceder los 30 caracteres");
                RuleFor(x => x.Sigla)
                  .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                  .MaximumLength(20).WithMessage("El nombre no puede exceder los 20 caracteres");

                RuleFor(x => x.IdIdioma)
                .NotEmpty().WithMessage("Ingrese el idioma, no se puede enviar un campo vacío");


                RuleFor(x => x.IdNivel)
                .NotEmpty().WithMessage("Ingrese el nivel, no se puede enviar un campo vacío");
                
            }
        }
        public async Task<ModuloDTO> Handle(CreateModulo request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), request.IdIdioma,  cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de modulo ya existe" });
            }

            if (await SiglaExiste(request.Sigla.Trim(), request.IdIdioma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla de modulo ya existe" });
            }  

            var moduloData = new ModuloDTO
            {
                Nombre = request.Nombre.Trim(),
                Sigla = request.Sigla.Trim(),
                //FechaInicio = request.FechaInicio,
                //FechaFin = request.FechaFin,
                IdNivel = request.IdNivel,
                IdIdioma = request.IdIdioma,
            };

            var nuevoModulo = await _modulorepository.RegisterModulo(moduloData, cancellationToken);

            if (nuevoModulo == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del modulo, verifique que los datos enviados sean validos" });
            }
            return nuevoModulo;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Modulo
                .AnyAsync(i => i.Nombre == nombre && i.IdIdioma == idIdioma && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> SiglaExiste(string sigla, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Modulo
                .AnyAsync(i => i.Sigla == sigla && i.IdIdioma == idIdioma && i.Habilitado == true, cancellationToken);
        }      
    }
}
