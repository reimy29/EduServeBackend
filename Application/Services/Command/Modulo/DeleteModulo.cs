using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Modulo
{
    public class DeleteModulo : IRequest<IActionResult>
    {
        public Guid IdModulo { get; set; }
    }
}
