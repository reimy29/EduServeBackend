using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.CursoExtra
{
    public class DeleteCursoExtra : IRequest<IActionResult>
    {
        public Guid IdCursoExtra { get; set; }
    }
}
