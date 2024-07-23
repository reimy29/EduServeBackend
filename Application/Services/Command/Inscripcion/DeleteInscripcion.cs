using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Inscripcion
{
    public class DeleteInscripcion : IRequest<IActionResult>
    {
        public Guid IdInscripcion { get; set; }
    }
}
