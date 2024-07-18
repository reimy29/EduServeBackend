using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Models;
using AutoMapper;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class DeleteIdiomaHandler : IRequestHandler<DeleteIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;
        public DeleteIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;          
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
    }
        public async Task<IActionResult> Handle(DeleteIdioma request, CancellationToken cancellationToken)
        {
            var idioma = (Idioma)_httpContextAccessor.HttpContext.Items["Idioma"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";
            idioma.EliminadoEn = DateTime.Now;
            idioma.EliminadoPor = userNameSesion;
            idioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
