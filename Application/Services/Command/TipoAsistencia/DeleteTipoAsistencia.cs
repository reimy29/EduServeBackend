using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.TipoAsistencia
{
    public class DeleteTipoAsistencia : IRequest<IActionResult>
    {
        public Guid IdTipoAsistencia { get; set; }
    }
}
