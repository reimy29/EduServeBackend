using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class UpdateModuloHandler : IRequestHandler<UpdateModulo, ModuloDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateModuloHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaModulo : AbstractValidator<UpdateIdioma>
        {
            public ValidaModulo()
            {
                RuleFor(x => x.Nombre)
                    .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                    .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.Sigla)
                    .NotEmpty().WithMessage("Ingrese la sigla, no se puede enviar un campo vacío")
                    .MaximumLength(15).WithMessage("La sigla no puede exceder los 15 caracteres");
            }
        }

        public async Task<ModuloDTO> Handle(UpdateModulo request, CancellationToken cancellationToken)
        {
            var modulo = (Modulo)_httpContextAccessor.HttpContext.Items["Modulo"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, request.IdModulo, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await SiglaExiste(request.Sigla, request.IdModulo, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla ya existe" });
            }

            modulo.Nombre = request.Nombre ?? modulo.Nombre;
            modulo.Sigla = request.Sigla ?? modulo.Sigla;
            modulo.IdIdioma = request.IdIdioma ?? modulo.IdIdioma;
            modulo.IdNivel = request.IdNivel ?? modulo.IdNivel;
            modulo.ActualizadoEn = DateTime.Now;
            modulo.ActualizadoPor = userNameSesion;
            if (Enum.TryParse(request.Estado, out   ModuloEstado estado))
            {
                modulo.Estado = estado;
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El valor de Modulo no es válido" });
            }

            await _context.SaveChangesAsync(cancellationToken);
            var moduloActualizado = _mapper.Map<ModuloDTO>(modulo);
            return moduloActualizado;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Nombre == nombre && i.IdIdioma != idIdioma && i.Habilitado == true, cancellationToken);
        }

        private async Task<bool> SiglaExiste(string sigla, Guid? idIdioma, CancellationToken cancellationToken)
        {
            return await _context.Idioma
                .AnyAsync(i => i.Sigla == sigla && i.IdIdioma != idIdioma && i.Habilitado == true, cancellationToken);
        }
    }
}
