using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class DeleteIdioma : IRequest<IActionResult>
    {
        public Guid IdIdioma { get; set; }
    }
}
