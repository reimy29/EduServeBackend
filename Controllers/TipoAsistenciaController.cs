using EduServer_Plataform.Application.Services.Command.TipoAsistencia;
using EduServer_Plataform.Application.Services.Queries.TipoAsistencia;
using EduServer_Plataform.Controllers.ModelsDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("type-asistence")]
    [ApiController]
    public class TipoAsistenciaController : CustomControllerBase
    {
        [Authorize(Roles = "ADM,DOC,SECT")]
        [HttpGet]
        public async Task<List<object>> ObtenerTipo()
        {
            return await Mediator.Send(new GetTipoAsistencia());
        }

    }
}
