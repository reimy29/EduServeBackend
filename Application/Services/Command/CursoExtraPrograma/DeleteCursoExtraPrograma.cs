using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.CursoExtraPrograma
{
    public class DeleteCursoExtraPrograma : IRequest<IActionResult>
    {
        public Guid IdCursoExtraPrograma { get; set; }
    }
}
