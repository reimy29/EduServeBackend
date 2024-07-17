using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class DeletePrograma : IRequest<IActionResult>
    {
        public Guid IdPrograma { get; set; }
    }
}
