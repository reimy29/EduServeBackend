using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Application.Services.Queries.Docente;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("docente")]
    [ApiController]
    public class DocenteController : CustomControllerBase
    {
        /*[Authorize(Roles = "ADM,SECT,DOC")]
        [HttpGet("{name}")]
        public async Task<ActionResult<List<object>>> GetDocenteName(string name)
        {
            return await Mediator.Send(new GetDocentebyName { nombreCompleto = name });
        }*/

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost()]
        public async Task<ActionResult<int>> CreateDocente(CreateDocente data)
        {
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPost("pagination")]
        public async Task<ActionResult<PaginacionModel>> PaginationDocente(PaginationDocente data)
        {   
            return await Mediator.Send(data);
        }

        [Authorize(Roles = "ADM,SECT")]
        [HttpPut()]
        public async Task<ActionResult<int>> UpdateDocente(UpdateDocente data)
        {
            return await Mediator.Send(data);
        }


<<<<<<< HEAD
       /* [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteDocente(string idDocente)
        {
            return await Mediator.Send(new DeleteDocente { IdDocente = idDocente });
        }*/
=======
        [Authorize(Roles = "ADM,SECT")]
        [HttpDelete("{cod}")]
        public async Task<ActionResult<int>> DeleteDocente(Guid id)
        {
            return await Mediator.Send(new DeleteDocente { IdPersona = id });
        }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
