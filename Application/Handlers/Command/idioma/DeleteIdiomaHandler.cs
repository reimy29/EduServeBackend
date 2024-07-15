using EduServer_Plataform.Application.Services.Command.Idioma;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Models;
using AutoMapper;

namespace EduServer_Plataform.Application.Handlers.Command.idioma
{
    public class DeleteIdiomaHandler : IRequestHandler<DeleteIdioma, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteIdiomaHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;          
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> Handle(DeleteIdioma request, CancellationToken cancellationToken)
        {
            var idioma = (Idioma)_httpContextAccessor.HttpContext.Items["Idioma"];

            idioma.EliminadoEn = DateTime.Now;
            idioma.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            idioma.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }

    }
}
