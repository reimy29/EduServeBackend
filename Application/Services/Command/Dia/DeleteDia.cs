using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Dia
{
    public class DeleteDia : IRequest<IActionResult>
    {
        public Guid IdDia { get; set; }
    }
}
