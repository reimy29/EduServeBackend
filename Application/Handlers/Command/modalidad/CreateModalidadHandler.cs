using EduServer_Plataform.Application.Services.Command.Modalidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Modalidad;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modalidad
{
    public class CreateModalidadHandler : IRequestHandler<CreateModalidad, ModalidadDTO>
    {
        private readonly IModalidad _modalidadrepository;
        private readonly eduserverContext _context;

        public CreateModalidadHandler(IModalidad modalidadrepository, eduserverContext context)
        {
            _modalidadrepository = modalidadrepository;
            _context = context;
        }
        public class ValidaModalidad : AbstractValidator<CreateModalidad>
        {
            public ValidaModalidad()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Modalidad
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }

        public async Task<ModalidadDTO> Handle(CreateModalidad request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de modalidad ya existe" });
            }

            var modalidadData = new ModalidadDTO
            {
                Nombre = request.Nombre.Trim()
            };

            var nuevoModalidad = await _modalidadrepository.RegisterModalidad(modalidadData, cancellationToken);

            if (nuevoModalidad == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la modalidad, verifique que los datos enviados sean validos" });
            }
            return nuevoModalidad;
        }
    }
}
