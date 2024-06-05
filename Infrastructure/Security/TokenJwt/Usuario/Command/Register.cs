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
    public class Register
    {
        public class Ejecute : IRequest<UsuarioDto>
        {
            public string? Username { get; set; }
            public string? Password { get; set; }
        }

        public class Validador : AbstractValidator<Ejecute>
        {
            public Validador()
            {
                RuleFor(x => x.Username).NotEmpty().WithMessage("El usuario no puede estar vacio");
                RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña no puede ser vacía")
                                        .MinimumLength(8).WithMessage("Debe ingresar una contraseña de 8 o mas digitos");
            }
        }



        public class Manejador : IRequestHandler<Ejecute, UsuarioDto>
        {
            private readonly eduserverContext _context;
            private readonly UserManager<UserValidate> _userManager;
            private readonly IJWTGenerator _jwtGenerator;

            public Manejador(eduserverContext context, UserManager<UserValidate> userManager, IJWTGenerator jwtGenerator)
            {
                _context = context;
                _userManager = userManager;
                _jwtGenerator = jwtGenerator;
            }


            public async Task<UsuarioDto> Handle(Ejecute request, CancellationToken cancellationToken)
            {

                var existeUsername = await _context.Users.Where(u => u.UserName == request.Username).AnyAsync();
                if (existeUsername)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "El Nombre de usuario ya existe", response = false });
                }

                var usuario = new UserValidate
                {
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3),
                    UserName = request.Username
                };

                var resultado = await _userManager.CreateAsync(usuario, request.Password);

                if (resultado.Succeeded)
                {
                    return new UsuarioDto
                    {
                        Token = _jwtGenerator.Creartoken(usuario, null),
                        Username = usuario.UserName,
                        Response = true,
                        EndDate = usuario.EndDate,
                        Id = usuario.Id,
                    };
                }

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo agregar el nuevo usuario, verifique los datos enviados", response = false });
            }
        }
    }
}
