using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Docente
{
    public class DeleteDocente : IRequest<IActionResult>
    {
        public Guid IdDocente { get; set; }        
    }
}
