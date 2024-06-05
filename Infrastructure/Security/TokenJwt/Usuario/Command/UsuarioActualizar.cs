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

        public class UpdateUser : IRequest<UsuarioDto>
        {
            public string Password { get; set; }
            public string Username { get; set; }
        }
        public class Validador : AbstractValidator<UpdateUser>
        {
            public Validador()
            {
                RuleFor(x => x.Username).NotEmpty().WithMessage("El usuario no puede estar vacio");
                RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña no puede ser vacía")
                                        .MinimumLength(8).WithMessage("Debe ingresar una contraseña de 8 o mas digitos"); ;
            }
        }
        public class Handler : IRequestHandler<UpdateUser, UsuarioDto>
        {
            private readonly eduserverContext _context;
            private readonly UserManager<UserValidate> _userManager;
            private readonly IJWTGenerator _jwtGenerator;
            private IPasswordHasher<UserValidate> _passwordhasher;

            public Handler(eduserverContext context, UserManager<UserValidate> userManager, IJWTGenerator jwtGenerator, IPasswordHasher<UserValidate> passwordhasher)
            {
                _context = context;
                _userManager = userManager;
                _jwtGenerator = jwtGenerator;
                _passwordhasher = passwordhasher;
            }

            public async Task<UsuarioDto> Handle(UpdateUser request, CancellationToken cancellationToken)
            {
                var usuarioIdent = await _userManager.FindByNameAsync(request.Username);
                if (usuarioIdent == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontro el usuario", response = false });
                }

                var resultado = await _context.Users.Where(x => x.UserName != request.Username).AnyAsync();

                if (resultado)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { info = "El nombre ingresado ya esta registrado con otro usuario", response = false });
                }

                usuarioIdent.PasswordHash = _passwordhasher.HashPassword(usuarioIdent, request.Password);
                usuarioIdent.StartDate = DateTime.Now;
                usuarioIdent.EndDate = DateTime.Now.AddMonths(3);

                var userUpdate = await _userManager.UpdateAsync(usuarioIdent);
                var listaRolUser = await _userManager.GetRolesAsync(usuarioIdent);


                if (userUpdate.Succeeded)
                {
                    return new UsuarioDto
                    {
                        Username = usuarioIdent.UserName,
                        Token = _jwtGenerator.Creartoken(usuarioIdent, listaRolUser.ToList()),
                        EndDate = usuarioIdent.EndDate,
                        Response = true
                    };
                }

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se logro actualizar el usuario, Verifique nuevamente los datos ingresados", response = false });
            }
        }
    }
}
