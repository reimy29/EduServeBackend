using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class DeleteModalidad : IRequest<IActionResult>
    {
        public Guid IdModalidad { get; set; }
    }
}
