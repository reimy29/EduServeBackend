using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.PlazoNotas
{
    public class DeletePlazoNotas : IRequest<IActionResult>
    {
        public Guid IdPlazoNotas { get; set; }
    }
}
