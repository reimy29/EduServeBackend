using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Provincia;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.provincia
{
    public class UpdateProvinciaHandler : IRequestHandler<UpdateProvincia, ProvinciaDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateProvinciaHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public class ValidaProvincia : AbstractValidator<UpdateProvincia>
        {
            public ValidaProvincia()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

            }
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Provincia
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        public async Task<ProvinciaDTO> Handle(UpdateProvincia request, CancellationToken cancellationToken)
        {
            var provincia = (Provincia)_httpContextAccessor.HttpContext.Items["Provincia"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            provincia.Nombre = request.Nombre ?? provincia.Nombre;
            provincia.IdDepartamento = request.IdDepartamento ?? provincia.IdDepartamento;
            provincia.ActualizadoEn = DateTime.Now;
            provincia.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var provinciaActualizado = _mapper.Map<ProvinciaDTO>(provincia);
            return provinciaActualizado;
        }
    }
}
