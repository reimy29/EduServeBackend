using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class DeletePersona : IRequest<IActionResult>
    {
        public Guid IdPersona { get; set; }
    }
}
