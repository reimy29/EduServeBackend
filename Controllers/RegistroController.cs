using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Application.Services.Queries.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace EduServer_Plataform.Controllers
{
    [Route("registro")]
    [ApiController]
    public class RegistroController : CustomControllerBase
    {
        [HttpPost()]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Grupo>))]
        [ServiceFilter(typeof(ValidarExisteEntidadByBodyId<Estudiante>))]
        public async Task<ActionResult<RegistroDTO>> CreateRegistro(CreateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult<RegistroDTO>> UpdateRegistro(Guid id, UpdateRegistro data, CancellationToken cancellationToken)
        {
            data.IdRegistro = id;
            return await Mediator.Send(data, cancellationToken);
        }

        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<IActionResult> DeleteRegistro(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteRegistro { IdRegistro = id }, token);
        }

        [HttpGet()]
        public async Task<ActionResult<IEnumerable<RegistroDTO>>> GetAllRegistro()
        {
            return await Mediator.Send(new GetAllRegistros());
        }

        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<Registro>))]
        public async Task<ActionResult<RegistroDTO>> GetOneRegistro(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetRegistroId { IdRegistro = id }, cancellationToken);
        }
    }
}
