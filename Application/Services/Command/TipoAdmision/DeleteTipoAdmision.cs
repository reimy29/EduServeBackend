using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.TipoAdmision
{
    public class DeleteTipoAdmision : IRequest<IActionResult>
    {
        public Guid IdTipoAdmision { get; set; }
    }
}
