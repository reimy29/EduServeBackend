using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("asistence")]
    [ApiController]
    public class TipoAsistenciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM")]
        [HttpGet]
        public async Task<IEnumerable<TipoDTO>> ObtenerTipo()
        {
            return await Mediator.Send(new GetTipoAsistencia());
        }

        [Authorize(Roles = "ADM")]
        [HttpPost]
        public async Task<ActionResult<int>> CrearTipoAsistencia(CreateTipoAsistencia data, CancellationToken token)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateTipoAsistencia(UpdateTipoAsistencia data, CancellationToken token)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteTipo(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteTipoAsistencia { idTipo = id});
        }
    }
}
