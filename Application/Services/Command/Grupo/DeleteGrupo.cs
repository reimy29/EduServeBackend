using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Grupo
{
    public class DeleteGrupo : IRequest<IActionResult>
    {
        public Guid IdGrupo { get; set; }
    }
}
