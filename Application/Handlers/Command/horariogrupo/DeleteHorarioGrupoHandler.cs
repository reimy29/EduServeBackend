using EduServer_Plataform.Application.Services.Command.HorarioGrupo;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.horariogrupo
{
    public class DeleteHorarioGrupoHandler : IRequestHandler<DeleteHorarioGrupo, IActionResult>
    {
        private readonly eduserverContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DeleteHorarioGrupoHandler(eduserverContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Handle(DeleteHorarioGrupo request, CancellationToken cancellationToken)
        {
            var horariogrupo = (HorarioGrupo)_httpContextAccessor.HttpContext.Items["HorarioGrupo"];

            horariogrupo.EliminadoEn = DateTime.Now;
            horariogrupo.EliminadoPor = "yo luis, te elimine"; //despues se cambio por user en sesion
            horariogrupo.Habilitado = false;
            await _context.SaveChangesAsync(cancellationToken);
            return new NoContentResult();
        }
    }
}
