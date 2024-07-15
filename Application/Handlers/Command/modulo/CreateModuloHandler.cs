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
            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await SiglaExiste(request.Sigla, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla ya existe" });
            }

            if (!await IdiomaExiste(request.IdIdioma, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = $"El idioma con id: {request.IdIdioma} no existe" });
            }

            if (!await NivelExiste(request.IdNivel, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = $"El nivel con id: {request.IdNivel} no existe" });
            }

            var moduloData = new ModuloDTO
            {
                Nombre = request.Nombre,
                Sigla = request.Sigla,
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

        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Modulo
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> SiglaExiste(string sigla, CancellationToken cancellationToken)
        {
            return await _context.Modulo
                .AnyAsync(i => i.Sigla == sigla && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> IdiomaExiste(Guid idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.IdIdioma == idIdioma && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> NivelExiste(Guid idNivel, CancellationToken cancellationToken)
        {
            return await _context.Nivel
                .AnyAsync(n => n.IdNivel == idNivel && n.Habilitado == true, cancellationToken);
        }

    }
}
