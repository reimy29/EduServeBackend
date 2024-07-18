using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.EleccionIdioma
{
    public class DeleteEleccionIdioma : IRequest<IActionResult>
    {
        public Guid IdEleccionIdioma { get; set; }
    }
}
