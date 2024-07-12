using EduServer_Plataform.Application.Services.Command.Departamento;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("departamento")]
    [ApiController]
    public class DepartamentoController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateDepartamento (CreateDepartamento data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateDepartamento (UpdateDepartamento data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteDepartamento (Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteDepartamento { IdDepartamento = id }, token);
        }
    }
}
