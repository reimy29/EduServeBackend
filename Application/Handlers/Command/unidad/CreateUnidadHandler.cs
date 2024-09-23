using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Unidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class CreateUnidadHandler : IRequestHandler<CreateUnidad, UnidadDTO>
    {
        private readonly IUnidad _unidadrepository;
        private readonly eduserverContext _context;

        public CreateUnidadHandler(IUnidad unidadrepository, eduserverContext context)
        {
            _unidadrepository = unidadrepository;
            _context = context;
        }
        public class ValidaUnidad : AbstractValidator<CreateUnidad>
        {
            public ValidaUnidad()
            {

                RuleFor(x => x.NroUnidad).NotEmpty().WithMessage("Ingrese el numero de unidad, no se puede envia un campo vacio");

                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.IdModulo).NotEmpty().WithMessage("Ingrese el modulo, no se puede enviar un campo vacio");
            }
        }
        private async Task<bool> NroUnidadExiste(int nrounidad, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.NroUnidad == nrounidad && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> IdModuloExiste(Guid idmodulo, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.IdModulo == idmodulo && i.Habilitado == true, cancellationToken);
        }

        public async Task<UnidadDTO> Handle(CreateUnidad request, CancellationToken cancellationToken)
        {
            if (await NroUnidadExiste(request.NroUnidad, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El numero de unidad ya existe" });
            }

            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await IdModuloExiste(request.IdModulo, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El modulo ya existe" });
            }

            var unidadData = new UnidadDTO
            {
                NroUnidad = request.NroUnidad,
                Nombre = request.Nombre.Trim(),
                Descripcion = request.Descripcion.Trim(),
                Documento = request.Documento,
                NombreDocumento = request.NombreDocumento,
                IdModulo = request.IdModulo
            };

            var nuevoUnidad = await _unidadrepository.RegisterUnidad(unidadData, cancellationToken);

            if (nuevoUnidad == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la unidad, verifique que los datos enviados sean validos" });
            }
            return nuevoUnidad;
        }
    }
}
