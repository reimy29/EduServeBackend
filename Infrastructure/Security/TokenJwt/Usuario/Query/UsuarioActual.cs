using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Usuario.Query
{
    public class UsuarioActual
    {
        public class Ejecutar : IRequest<UsuarioDto>
        {
        }
        public class Manejador : IRequestHandler<Ejecutar, UsuarioDto>
        {
            private readonly UserManager<IdentityUser> _userManager;
            private readonly IJWTGenerator _jwtGenerador;
            private readonly IUserSesion _usuarioSesion;


            public Manejador(UserManager<IdentityUser> userManager, IJWTGenerator jwtGenerador, IUserSesion userSesion)
            {
                _userManager = userManager;
                _jwtGenerador = jwtGenerador;
                _usuarioSesion = userSesion;
            }


            public async Task<UsuarioDto> Handle(Ejecutar request, CancellationToken cancellationToken)
            {
                var usuario = await _userManager.FindByNameAsync(_usuarioSesion.ObtenerUsuarioSesion());

                var listaRoles = await _userManager.GetRolesAsync(usuario);

                return new UsuarioDto
                {
                    Username = usuario.UserName,
                    Token = _jwtGenerador.Creartoken(usuario, listaRoles.ToList())
                };
            }
        }
    }
}
