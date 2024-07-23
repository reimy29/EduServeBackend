using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Pais;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Net;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;

namespace EduServer_Plataform.Application.Handlers.Command.pais
{
    public class UpdatePaisHandler : IRequestHandler<UpdatePais, PaisDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdatePaisHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion) 
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaPais : AbstractValidator<UpdatePais>
        {
            public ValidaPais()
            {
                RuleFor(x => x.Nombre)
                    .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                    .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");
               
            }
        }
        private async Task<bool> NombreExiste(string nombre, Guid? idPais, CancellationToken cancellationToken)
        {
            return await _context.Pais
                .AnyAsync(i => i.Nombre == nombre && i.IdPais != idPais && i.Habilitado == true, cancellationToken);
        }

        public async Task<PaisDTO> Handle(UpdatePais request, CancellationToken cancellationToken)
        {
            var pais = (Pais)_httpContextAccessor.HttpContext.Items["Pais"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            if (await NombreExiste(request.Nombre, request.IdPais, cancellationToken))
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre ya existe" });
            }

            pais.Nombre = request.Nombre ?? pais.Nombre;
            pais.ActualizadoEn = DateTime.Now;
            pais.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var paisActualizado = _mapper.Map<PaisDTO>(pais);
            return paisActualizado;
        }
    }
}
