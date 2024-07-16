using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class DeletePais : IRequest<IActionResult>
    {
        public Guid IdPais { get; set; }
    }
}
