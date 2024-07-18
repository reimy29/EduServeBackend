using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Horario
{
    public class DeleteHorario : IRequest<IActionResult>
    {
        public Guid IdHorario { get; set; }
    }
}
