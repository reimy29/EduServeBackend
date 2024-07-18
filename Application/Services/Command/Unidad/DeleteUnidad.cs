using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Unidad
{
    public class DeleteUnidad : IRequest<IActionResult>
    {
        public Guid IdUnidad { get; set; }
    }
}
