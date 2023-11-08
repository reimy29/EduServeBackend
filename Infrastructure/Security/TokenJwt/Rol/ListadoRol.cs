using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduServer_Plataform.Infrastructure.Security.TokenJwt.Rol
{
    public class ListadoRol
    {
        public class lista : IRequest<List<IdentityRole>>
        {
        }

        public class Manejador : IRequestHandler<lista, List<IdentityRole>>
        {
            private readonly eduserverContext _context;
            public Manejador(eduserverContext gimnasioContext)
            {
                _context = gimnasioContext;
            }

            public Task<List<IdentityRole>> Handle(lista request, CancellationToken cancellationToken)
            {
                var roles = _context.Roles.ToListAsync();
                return roles;
            }
        }
    }
}
