using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateRegistro(UpdateRegistro data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteRegistro(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteRegistro { IdRegistro = id }, token);
        }
    }
}
