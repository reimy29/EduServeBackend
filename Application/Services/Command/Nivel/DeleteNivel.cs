using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class DeleteNivel : IRequest<IActionResult>
    {
        public Guid IdNivel { get; set; }
    }
}
