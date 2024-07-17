using EduServer_Plataform.Application.Services.Command.Programa;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Programa;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.programa
{
    public class CreateProgramaHandler : IRequestHandler<CreatePrograma, ProgramaDTO>
    {
        private readonly IPrograma _programarepository;
        private readonly eduserverContext _context;

        public CreateProgramaHandler(IPrograma programarepository, eduserverContext context)
        {
            _programarepository = programarepository;
            _context = context;
        }
        public class ValidaPrograma : AbstractValidator<CreatePrograma>
        {
            public ValidaPrograma()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.Duracion)
                   .NotEmpty().WithMessage("Ingrese la duracion del programa, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.TotalPrecio)
                   .NotEmpty().WithMessage("Ingrese el precio del programa, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> DuracionExiste(string duracion, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.Duracion == duracion && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> TotalPrecioExiste(string totalprecio, CancellationToken cancellationToken)
        {
            return await _context.Programa
                .AnyAsync(i => i.TotalPrecio == totalprecio && i.Habilitado == true, cancellationToken);
        }

        public async Task<ProgramaDTO> Handle(CreatePrograma request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await DuracionExiste(request.Duracion, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La descripcion ya existe" });
            }

            if (await TotalPrecioExiste(request.TotalPrecio, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El total de precio ya existe" });
            }

            var programaData = new ProgramaDTO
            {
                Nombre = request.Nombre,
                Duracion = request.Duracion,
                TotalPrecio = request.TotalPrecio
            };

            var nuevoPrograma = await _programarepository.RegisterPrograma(programaData, cancellationToken);

            if (nuevoPrograma == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del programa, verifique que los datos enviados sean validos" });
            }
            return nuevoPrograma;
        }
    }
}
