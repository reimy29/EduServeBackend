using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class DeleteRegistro : IRequest<IActionResult>
    {
        public Guid IdRegistro { get; set; }
    }
}
