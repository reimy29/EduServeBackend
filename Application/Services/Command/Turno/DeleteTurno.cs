using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Turno
{
    public class DeleteTurno : IRequest<IActionResult>
    {
        public Guid IdTurno { get; set; }
    }
}
