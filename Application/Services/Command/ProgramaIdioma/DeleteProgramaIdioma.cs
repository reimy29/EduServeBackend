using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.ProgramaIdioma
{
    public class DeleteProgramaIdioma : IRequest<IActionResult>
    {
        public Guid IdProgramaIdioma { get; set; }
    }
}
