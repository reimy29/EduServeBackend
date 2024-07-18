using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class DeleteEstudiante : IRequest<IActionResult>
    {
        public Guid IdEstudiante { get; set; }
    }
}
