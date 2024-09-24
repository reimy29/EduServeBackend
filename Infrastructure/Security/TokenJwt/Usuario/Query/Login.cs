using AutoMapper;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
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
            private readonly UserManager<UserValidate> _userManager;
            private readonly SignInManager<UserValidate> _signInManager;
            private readonly eduserverContext _context;
            private readonly IMapper _mapper;
            private readonly IJWTGenerator _jwtGen;

            public Manejador(UserManager<UserValidate> userManager, SignInManager<UserValidate> signInManager, IJWTGenerator jwtGen, eduserverContext context, IMapper mapper)
            {
                _userManager = userManager;
                _signInManager = signInManager;
                _jwtGen = jwtGen;
                _context = context;
                _mapper = mapper;
            }



            public async Task<UsuarioDto> Handle(Ejecuta request, CancellationToken cancellationToken)
            {
                /// Inicio: 19/11/2023   Fin: 19/02/2024         FechaActual: 25/11/2023    
                var usuario = await _userManager.FindByNameAsync(request.UserName);
                var fechaActual = DateTime.Now;
                var fechaFinal = usuario.EndDate;
                

                var persona = _context.Persona.Where(x => x.Usuarioid == usuario.Id).Select(x => new { x.Nombre, x.Apellido }).FirstOrDefault();


                if (usuario == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontró el usuario", response = false });
                }

               /* if (fechaFinal < fechaActual)
                {
                    throw new HandlerException(HttpStatusCode.Conflict, new { info = "Hola, parece que ha pasado un tiempo desde que cambiaste tu contraseña por última vez. Por tu seguridad, te recomendamos que actualices tu contraseña ahora.", response = false });
                }*/

                //if (persona == null)
                //{
                //    throw new HandlerException(HttpStatusCode.BadRequest, new { info = "Este usuario no esta asignado a una persona", response = false });
                //}

                var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, request.Password, false);

                var listaRoles = await _userManager.GetRolesAsync(usuario);


                if (resultado.Succeeded)
                {
                    return new UsuarioDto
                    {
                        Id = usuario.Id,
                        Token = _jwtGen.Creartoken(usuario, listaRoles.ToList()),
                        Username = usuario.UserName,
                        Nombre = persona.Nombre,
                        Apellido = persona.Apellido,
                        EndDate = usuario.EndDate,
                        Response = true
                    };
                }
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Usuario o contraseña incorrectos", response = false });
            }
        }
    }
}
