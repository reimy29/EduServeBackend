using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Query
{
    public class Login
    {
        public class Ejecuta : IRequest<UsuarioDto>
        {
            public string UserName { get; set; }
            public string Password { get; set; }
        }


        public class EjecutaValidacion : AbstractValidator<Ejecuta>
        {
            public EjecutaValidacion()
            {
                RuleFor(x => x.UserName).NotEmpty();
                RuleFor(x => x.Password).NotEmpty();
            }
        }



        public class Manejador : IRequestHandler<Ejecuta, UsuarioDto>
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly SignInManager<IdentityUser> _signInManager;
            private readonly IJWTGenerator _jwtGen;

            public Manejador(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, IJWTGenerator jwtGen)
            {
                _userManager = userManager;
                _signInManager = signInManager;
                _jwtGen = jwtGen;
            }



            public async Task<UsuarioDto> Handle(Ejecuta request, CancellationToken cancellationToken)
            {
                var usuario = await _userManager.FindByNameAsync(request.UserName);

                if (usuario == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontró el usuario", response = false });
                }
                var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, request.Password, false);

                var listaRoles = await _userManager.GetRolesAsync(usuario);


                if (resultado.Succeeded)
                {
                    return new UsuarioDto
                    {
                        id = usuario.Id,
                        Token = _jwtGen.Creartoken(usuario, listaRoles.ToList()),
                        Username = usuario.UserName,
                        response = true
                    };
                }

                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No autorizado", response = false });

            }
        }
    }
}
