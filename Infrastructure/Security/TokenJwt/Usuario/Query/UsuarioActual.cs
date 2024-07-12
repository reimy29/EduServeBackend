using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Query
{
    public class UsuarioActual
    {
        public class Ejecutar : IRequest<UsuarioDto>
        {
        }
        public class Manejador : IRequestHandler<Ejecutar, UsuarioDto>
        {
            private readonly UserManager<UserValidate> _userManager;
            private readonly IJWTGenerator _jwtGenerador;
            private readonly IUserSesion _usuarioSesion;
            private readonly eduserverContext _context;


            public Manejador(UserManager<UserValidate> userManager, IJWTGenerator jwtGenerador, IUserSesion userSesion, eduserverContext context)
            {
                _userManager = userManager;
                _jwtGenerador = jwtGenerador;
                _usuarioSesion = userSesion;
                _context = context;
            }


            public async Task<UsuarioDto> Handle(Ejecutar request, CancellationToken cancellationToken)
            {
                var usuario = await _userManager.FindByNameAsync(_usuarioSesion.ObtenerUsuarioSesion());

                var username = _context.Persona.FirstOrDefault(b => b.Usuarioid == usuario.Id);

                if (username == null)
                {
                    throw new HandlerException(HttpStatusCode.NotFound, new { info = "No se encontró el usuario", response = false });
                }
                var codEst = _context.Estudiante.FirstOrDefault(e => e.IdPersona == username.IdPersona);

                var listaRoles = await _userManager.GetRolesAsync(usuario);

                if (codEst != null)
                {
                    return new UsuarioDto
                    {
                        Username = usuario.UserName,
<<<<<<< HEAD
                        IdEstudiante = codEst.IdEstudiante,
=======
                        //CodEstudiante = codEst.CodEstudiante,
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
                        NombreCompleto = username.NombreCompleto,
                        Token = _jwtGenerador.Creartoken(usuario, listaRoles.ToList())
                    };
                }
                return new UsuarioDto
                {
                    Username = usuario.UserName,
                    NombreCompleto = username.NombreCompleto,
                    Token = _jwtGenerador.Creartoken(usuario, listaRoles.ToList())
                };
            }
        }
    }
}
