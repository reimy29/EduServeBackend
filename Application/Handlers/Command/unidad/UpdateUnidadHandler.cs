using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Unidad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.unidad
{
    public class UpdateUnidadHandler : IRequestHandler<UpdateUnidad, UnidadDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateUnidadHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaUnidad : AbstractValidator<UpdateUnidad>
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
        private async Task<bool> NroUnidadExiste(int? nrounidad, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.NroUnidad == nrounidad && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> NombreExiste(string? nombre, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> IdModuloExiste(Guid? idmodulo, CancellationToken cancellationToken)
        {
            return await _context.Unidad
                .AnyAsync(i => i.IdModulo == idmodulo && i.Habilitado == true, cancellationToken);
        }
        public async Task<UnidadDTO> Handle(UpdateUnidad request, CancellationToken cancellationToken)
        {
            var unidad = (Unidad)_httpContextAccessor.HttpContext.Items["Unidad"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NroUnidadExiste(request.NroUnidad, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El numero de unidad ya existe" });
            }

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await IdModuloExiste(request.IdModulo, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El modulo ya existe" });
            }

            unidad.NroUnidad = request.NroUnidad ?? unidad.NroUnidad;
            unidad.Nombre = request.Nombre ?? unidad.Nombre;
            unidad.Descripcion = request.Descripcion ?? unidad.Descripcion;
            unidad.Documento = request.Documento ?? unidad.Documento;
            unidad.NombreDocumento = request.NombreDocumento ?? unidad.NombreDocumento;
            unidad.IdModulo = request.IdModulo ?? unidad.IdModulo;
            unidad.ActualizadoEn = DateTime.Now;
            unidad.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var unidadActualizado = _mapper.Map<UnidadDTO>(unidad);
            return unidadActualizado;
        }
    }
}
