using AutoMapper;
using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.organizacionsocial
{
    public class UpdateOrganizacionSocialHandler : IRequestHandler<UpdateOrganizacionSocial, OrganizacionSocialDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateOrganizacionSocialHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaOrganizacionSocial : AbstractValidator<UpdateOrganizacionSocial>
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
        public async Task<OrganizacionSocialDTO> Handle(UpdateOrganizacionSocial request, CancellationToken cancellationToken)
        {
            var organizacionsocial = (OrganizacionSocial)_httpContextAccessor.HttpContext.Items["OrganizacionSocial"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await DescripcionExiste(request.Descripcion, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La descripcion ya existe" });
            }

            organizacionsocial.Nombre = request.Nombre ?? organizacionsocial.Nombre;
            organizacionsocial.Descripcion = request.Descripcion ?? organizacionsocial.Descripcion;
            organizacionsocial.ActualizadoEn = DateTime.Now;
            organizacionsocial.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var organizacionsocialActualizado = _mapper.Map<OrganizacionSocialDTO>(organizacionsocial);
            return organizacionsocialActualizado;
        }
    }
}
