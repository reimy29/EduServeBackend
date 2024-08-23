using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Command
{
    public class UsuarioActualizar
    {

        public class UpdatePassword : IRequest<UsuarioDto>
        {
            public string CurrentPassword { get; set; }
            public string NewPassword { get; set; }
        }
        public class Validador : AbstractValidator<UpdatePassword>
        {
            public Validador()
            {
                RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("La contraseña actual no puede estar vacía");

                RuleFor(x => x.NewPassword).NotEmpty().WithMessage("La nueva contraseña no puede estar vacía")
                    .MinimumLength(8).WithMessage("Debe ingresar una contraseña de al menos 8 caracteres");
            }
        }
        public class Handler : IRequestHandler<UpdatePassword, UsuarioDto>
        {
            private readonly UserManager<UserValidate> _userManager;
            private readonly IJWTGenerator _jwtGenerator;
            private readonly IHttpContextAccessor _httpContextAccessor;

            public Handler(UserManager<UserValidate> userManager, IJWTGenerator jwtGenerator, IHttpContextAccessor httpContextAccessor)
            {
                _userManager = userManager;
                _jwtGenerator = jwtGenerator;
                _httpContextAccessor = httpContextAccessor;
            }

            public async Task<UsuarioDto> Handle(UpdatePassword request, CancellationToken cancellationToken)
            {
                // Obtener el usuario autenticado
                var userId = _userManager.GetUserId(_httpContextAccessor.HttpContext.User);
                var usuario = await _userManager.FindByIdAsync(userId);

                if (usuario == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "Usuario no encontrado", response = false });
                }

                // Verificar la contraseña actual
                var passwordCheck = await _userManager.CheckPasswordAsync(usuario, request.CurrentPassword);
                if (!passwordCheck)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "La contraseña actual es incorrecta", response = false });
                }

                // Cambiar la contraseña
                var result = await _userManager.ChangePasswordAsync(usuario, request.CurrentPassword, request.NewPassword);

                if (result.Succeeded)
                {
                    var roles = await _userManager.GetRolesAsync(usuario);
                    return new UsuarioDto
                    {
                        Username = usuario.UserName,
                        Token = _jwtGenerator.Creartoken(usuario, roles.ToList()),
                        EndDate = usuario.EndDate,
                        Response = true
                    };
                }

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo actualizar la contraseña", response = false });
            }
        }
    }
}
