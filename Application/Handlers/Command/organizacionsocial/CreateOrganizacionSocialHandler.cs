using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.OrganizacionSocial;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class CreateOrganizacionSocialHandler : IRequestHandler<CreateOrganizacionSocial, OrganizacionSocialDTO>
    {
        private readonly IOrganizacionSocial _organizaciosocialrepository;
        private readonly eduserverContext _context;

        public CreateOrganizacionSocialHandler(IOrganizacionSocial organizacionsocialrepository, eduserverContext context)
        {
            _organizaciosocialrepository = organizacionsocialrepository;
            _context = context;
        }
        public class ValidaOrganizacionSocial : AbstractValidator<CreateOrganizacionSocial>
        {
            public ValidaOrganizacionSocial()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.Descripcion)
                   .NotEmpty().WithMessage("Ingrese la descripcion, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("La descripcion no puede exceder los 60 caracteres");
            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.OrganizacionSocial
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> DescripcionExiste(string descripcion, CancellationToken cancellationToken)
        {
            return await _context.OrganizacionSocial
                .AnyAsync(i => i.Descripcion == descripcion && i.Habilitado == true, cancellationToken);
        }
        public async Task<OrganizacionSocialDTO> Handle(CreateOrganizacionSocial request, CancellationToken cancellationToken)
        {
            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await DescripcionExiste(request.Descripcion, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La descripcion ya existe" });
            }

            var organizacionsocialData = new OrganizacionSocialDTO
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion
            };

            var nuevoOrganizacionSocial = await _organizaciosocialrepository.RegisterOrganizacionSocial(organizacionsocialData, cancellationToken);

            if (nuevoOrganizacionSocial == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos de la organizacion social, verifique que los datos enviados sean validos" });
            }
            return nuevoOrganizacionSocial;
        }
    }
}
