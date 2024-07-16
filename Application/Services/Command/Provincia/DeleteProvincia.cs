using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Provincia
{
    public class DeleteProvincia : IRequest<IActionResult>
    {
        public Guid IdProvincia { get; set; }
    }
}
