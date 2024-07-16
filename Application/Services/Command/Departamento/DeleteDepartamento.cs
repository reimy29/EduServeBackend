using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class DeleteDepartamento : IRequest<IActionResult>
    {
        public Guid IdDepartamento { get; set; }
    }
}
