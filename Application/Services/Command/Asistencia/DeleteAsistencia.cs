using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class DeleteAsistencia : IRequest<IActionResult>
    {
        public Guid IdAsistencia { get; set; }
    }
}
