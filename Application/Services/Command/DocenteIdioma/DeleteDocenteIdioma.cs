using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.DocenteIdioma
{
    public class DeleteDocenteIdioma : IRequest<IActionResult>
    {
        public Guid IdDocenteIdioma { get; set; }
    }
}
