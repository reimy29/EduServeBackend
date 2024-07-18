using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.HorarioGrupo
{
    public class DeleteHorarioGrupo : IRequest<IActionResult>
    {
        public Guid IdHorarioGrupo { get; set; }
    }
}
