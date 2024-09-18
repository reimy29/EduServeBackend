using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Nivel;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using System.Net;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.nivel
{
    public class UpdateNivelHandler : IRequestHandler<UpdateNivel, NivelDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateNivelHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaNivel : AbstractValidator<UpdateNivel>
        {
            public ValidaNivel()
            {
                RuleFor(x => x.Nombre)
                    .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                    .MaximumLength(20).WithMessage("El nombre no puede exceder los 20 caracteres");           
            }
        }

        public async Task<NivelDTO> Handle(UpdateNivel request, CancellationToken cancellationToken)
        {
            var nivel = (Nivel)_httpContextAccessor.HttpContext.Items["Nivel"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, request.IdNivel, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            if (await SiglaExiste(request.Sigla, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La sigla ya existe" });
            }

            nivel.Nombre = request.Nombre ?? nivel.Nombre;
            nivel.Sigla = request.Sigla ?? nivel.Sigla;
            nivel.ActualizadoEn = DateTime.Now;
            nivel.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var nivelActualizado = _mapper.Map<NivelDTO>(nivel);
            return nivelActualizado;
        }

        private async Task<bool> NombreExiste(string nombre, Guid? IdNivel, CancellationToken cancellationToken)
        {
            return await _context.Nivel
                .AnyAsync(i => i.Nombre == nombre && i.IdNivel != IdNivel && i.Habilitado == true, cancellationToken);
        }
        private async Task<bool> SiglaExiste(string sigla, CancellationToken cancellationToken)
        {
            return await _context.Nivel
                .AnyAsync(i => i.Sigla == sigla && i.Habilitado == true, cancellationToken);
        }
    }
}
